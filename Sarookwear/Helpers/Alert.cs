using System.Web.Mvc;

public class AlertData
{
    public string Script { get; set; }
    public string Html { get; set; }
    public string Partial { get; set; }
    public string Title { get; set; }
    public int Count { get; set; }
    public string ReturnUrl { get; set; }
    public bool Success { get; set; }
    public string Model { get; set; }
    public string Paging { get; set; }
    public int ReturnFlag { get; set; }
    public long Id { get; set; }

    public string Key { get; set; }
    public string Code { get; set; }
    public string PhoneNumber { get; set; }
}
public class Alert
{
    public static JavaScriptResult Show(string title, string message, AlertMessageType type = AlertMessageType.info, AlertMessageAlignment layout = AlertMessageAlignment.bottom_right, bool dismissQueue = false)
    {
        string txt = "ssi_modal.notify('" + type + "', { position: '" + layout.ToString().Replace("_", " ") + "',title: '" + title + "', content: '" + message + "',});";

        return new JavaScriptResult() { Script = txt };
    }
}

public class ToastMessage
{
    public static JavaScriptResult Show(string title, string message, AlertMessageType type = AlertMessageType.info)
    {
        string txt = $"toastr.{type}('{message}','{title}')";

        return new JavaScriptResult() { Script = txt };
    }
}
public enum AlertMessageType
{
    success,
    error,
    info,
    warning,
    confirm

}
public enum AlertMessageAlignment
{
    bottom,
    bottom_left,
    bottom_right,
    center,
    center_left,
    center_right,
    top,
    top_left,
    top_right
}