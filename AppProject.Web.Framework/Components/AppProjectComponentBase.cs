using System;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace AppProject.Web.Framework.Components;

public abstract class AppProjectComponentBase : ComponentBase
{
    [Inject]
    protected NotificationService NotificationService { get; set; } = default!;

    [Inject]
    protected DialogService DialogService { get; set; } = default!;

    [Inject]
    protected NavigationManager NavigationManager { get; set; } = default!;

    protected Task NotifySuccessAsync(string message, string? title = null, double duration = 10000, Action<object>? notificationClick = null, object? payload = null) =>
        this.NotifyAsync(NotificationSeverity.Success, message, title, duration, notificationClick, payload);

    protected Task NotifyWarningAsync(string message, string? title = null, double duration = 10000, Action<object>? notificationClick = null, object? payload = null) =>
        this.NotifyAsync(NotificationSeverity.Warning, message, title, duration, notificationClick, payload);

    protected Task NotifyErrorAsync(string message, string? title = null, double duration = 10000, Action<object>? notificationClick = null, object? payload = null) =>
        this.NotifyAsync(NotificationSeverity.Error, message, title, duration, notificationClick, payload);

    protected Task NotifyInfoAsync(string message, string? title = null, double duration = 10000, Action<object>? notificationClick = null, object? payload = null) =>
        this.NotifyAsync(NotificationSeverity.Info, message, title, duration, notificationClick, payload);

    private Task NotifyAsync(NotificationSeverity severity, string message, string? title = null, double duration = 10000, Action<object>? notificationClick = null, object? payload = null)
    {
        this.NotificationService.Notify(new NotificationMessage()
        {
            Severity = severity,
            Summary = title,
            Duration = duration,
            Detail = message,
            Click = notificationClick,
            Payload = payload
        });

        return Task.CompletedTask;
    }

}
