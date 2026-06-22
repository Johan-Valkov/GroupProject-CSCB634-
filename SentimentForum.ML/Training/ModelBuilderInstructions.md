# Training the ML.NET moderation model

Use Visual Studio Model Builder with this file:

`SentimentForum.ML/Training/comments-dataset.tsv`

Recommended scenario:

- Task: Text classification
- Text column: `Text`
- Label column: `IsToxic`
- Algorithm: Text Classification / NAS-BERT
- Output model file: `CommentModeration.zip`

After training, copy the generated ZIP file to:

`SentimentForum.Web/MLModels/CommentModeration.zip`

The web application will automatically use the model if the file exists.
