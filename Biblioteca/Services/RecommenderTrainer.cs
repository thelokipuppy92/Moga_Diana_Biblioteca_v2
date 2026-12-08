using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Trainers;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Services;

public class RecommenderTrainer(LibraryContext db, IWebHostEnvironment env)
{
    // trainFraction: ce procent din setul de ANTRENARE folosim (curba de învățare, proiectul final).
    // Setul de test rămâne mereu același, ca să fie comparabil RMSE-ul între configurații.
    public async Task<(double Rmse, int Count)> TrainAsync(double trainFraction = 1.0)
    {
        // 1. citim evaluările din db.Rating și le transformăm în BookRating
        var ratings = await db.Rating.AsNoTracking()
            .Select(r => new BookRating { UserId = r.ReaderId, BookId = r.BookID, Rating = r.Stars })
            .ToListAsync();

        // 2. același pipeline ca în Î4 (Biblioteca.ML.Training)
        var ml = new MLContext(seed: 1);
        IDataView data = ml.Data.LoadFromEnumerable(ratings);
        var split = ml.Data.TrainTestSplit(data, testFraction: 0.2);

        var trainSet = split.TrainSet;
        if (trainFraction < 1.0)
            trainSet = ml.Data.TrainTestSplit(trainSet, testFraction: 1.0 - trainFraction).TrainSet;

        var options = new MatrixFactorizationTrainer.Options
        {
            MatrixColumnIndexColumnName = "UserKey",
            MatrixRowIndexColumnName = "BookKey",
            LabelColumnName = "Label",
            NumberOfIterations = 20,
            ApproximationRank = 16
        };
        var pipeline = ml.Transforms.Conversion.MapValueToKey("UserKey", "UserId")
            .Append(ml.Transforms.Conversion.MapValueToKey("BookKey", "BookId"))
            .Append(ml.Recommendation().Trainers.MatrixFactorization(options));

        ITransformer model = pipeline.Fit(trainSet);

        // 3. evaluăm pe setul de test (neschimbat) și salvăm modelul
        var metrics = ml.Regression.Evaluate(model.Transform(split.TestSet));
        var modelPath = Path.Combine(env.ContentRootPath, "MLModels", "BookRecommender.zip");
        ml.Model.Save(model, data.Schema, modelPath);

        var usedCount = ml.Data.CreateEnumerable<BookRating>(trainSet, reuseRowObject: false).Count();
        return (metrics.RootMeanSquaredError, usedCount);
    }
}
