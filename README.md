# GroupProject-CSCB634 - AI Moderated Forum

ASP.NET Core Razor Pages forum with automatic comment moderation.

## Demo accounts

- Admin: `admin@sentimentforum.local` / `Admin123!`
- Moderator: `moderator@sentimentforum.local` / `Moderator123!`
- User: `user@sentimentforum.local` / `User123!`

## Main functionality

- Users can submit forum comments.
- The moderation service analyzes every comment.
- Normal comments are published automatically.
- Toxic comments are placed in the moderation queue.
- Moderators can approve or reject flagged comments.
- Admins can activate/deactivate users and grant/remove moderator rights.
- Admins do not approve or reject comments.

## ML.NET model

The project contains a moderation dataset here:

`SentimentForum.ML/Training/comments-dataset.tsv`

Train the model with Visual Studio Model Builder:

- Task: Text classification
- Algorithm: NAS-BERT / Text Classification
- Text column: `Text`
- Label column: `IsToxic`
- Output: `CommentModeration.zip`

Copy the generated model to:

`SentimentForum.Web/MLModels/CommentModeration.zip`

If the model ZIP is missing, the web application uses a simple fallback moderation service so the demo remains usable.

## Run

Open `SentimentForum.Web/SentimentForum.Web.csproj` in Visual Studio and run the web project.

The database is SQLite and migrations are applied automatically on startup.
