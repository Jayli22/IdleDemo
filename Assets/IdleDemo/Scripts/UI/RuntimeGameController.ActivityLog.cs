namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddLog(string message, bool showToast = true)
        {
            activityLog.Insert(0, message);
            if (activityLog.Count > 8)
            {
                activityLog.RemoveAt(activityLog.Count - 1);
            }

            if (showToast)
            {
                ShowToast(message);
            }

            MarkUguiDirty();
        }
    }
}
