using System;
using AppProject.Resources;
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

    protected async Task ShowErrorMessageAsync(string message, string? title = null)
    {
        await this.DialogService.Alert(
            message,
            title ?? StringResource.GetStringByKey("Dialog_Error_Title"),
            new AlertOptions()
            {
                OkButtonText = StringResource.GetStringByKey("Dialog_Error_OkButton_Text")
            });
    }

    protected async Task ShowInfoMessageAsync(string message, string? title = null)
    {
        await this.DialogService.Alert(
            message,
            title ?? StringResource.GetStringByKey("Dialog_Info_Title"),
            new AlertOptions()
            {
                OkButtonText = StringResource.GetStringByKey("Dialog_Info_OkButton_Text")
            });
    }

    protected async Task<bool> ConfirmAsync(string message, string? title = null)
    {
        return (await this.DialogService.Confirm(
            message,
            title ?? StringResource.GetStringByKey("Dialog_Confirm_Title"),
            new ConfirmOptions()
            {
                OkButtonText = StringResource.GetStringByKey("Dialog_Confirm_YesButton_Text"),
                CancelButtonText = StringResource.GetStringByKey("Dialog_Confirm_NoButton_Text")
            })) ?? false;
    }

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
