# NoticeQueue.cs comments
Source: src/ModManager.Core/NoticeQueue.cs

## L19 `if (_notices.Count > Limit) _notices.Dequeue();`
Only the Alerts mod drains the queue. With it off or not installed the queue must not grow for the length of a game.
