using System;
using AppProject.Resources;
using AppProject.Web.Framework.Pages;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace AppProject.Web.Framework.Components;

public abstract class AppProjectComponentBase : ComponentBase
{
    private const string CenteredPositionStyle = "top:50% !important; left:50% !important; transform:translate(-50%,-50%) !important; position:fixed !important; min-height:auto; min-width:auto; width:auto";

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

    protected Task NavigateToPageAsync<TPage>(Dictionary<string, object>? routeParameters = null, Dictionary<string, object>? queryParameters = null, bool forceLoad = false)
        where TPage : AppProjectPageBase
    {
        this.NavigationManager.NavigateTo($"{typeof(TPage).Name}{this.GetParameters(routeParameters, queryParameters)}", forceLoad: forceLoad);

        return Task.CompletedTask;
    }

    protected async Task OpenDialogAsync<TPage>(string? title = null, Dictionary<string, object>? parameters = null, bool showClose = false, bool isDraggable = true, bool isResizable = true)
        where TPage : AppProjectPageBase
    {
        await this.OpenDialogWithDynamicAsync<TPage>(title, parameters, showClose, isDraggable, isResizable);
    }

    protected async Task<TResult> OpenDialogAsync<TPage, TResult>(string? title = null, Dictionary<string, object>? parameters = null, bool showClose = false, bool isDraggable = true, bool isResizable = true)
        where TPage : AppProjectPageBase
    {
        return await this.OpenDialogWithDynamicAsync<TPage>(title, parameters, showClose, isDraggable, isResizable);
    }

    protected Task CloseDialogAsync()
    {
        this.DialogService.Close();

        return Task.CompletedTask;
    }

    protected Task CloseDialogAsync<TResult>(TResult result)
    {
        this.DialogService.Close(result);

        return Task.CompletedTask;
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

    private async Task<dynamic> OpenDialogWithDynamicAsync<TPage>(string? title, Dictionary<string, object>? parameters, bool showClose, bool isDraggable, bool isResizable)
        where TPage : AppProjectPageBase
    {
        var options = new DialogOptions()
        {
            ShowClose = showClose,
            Draggable = isDraggable,
            Resizable = isResizable,
            Style = CenteredPositionStyle
        };

        return await this.DialogService.OpenAsync<TPage>(title, parameters, options);
    }

    private string GetParameters(Dictionary<string, object>? routeParameters = null, Dictionary<string, object>? queryParameters = null)
    {
        var result = string.Empty;

        if (routeParameters != null && routeParameters.Any())
        {
            result = $"/{string.Join("/", routeParameters.Select(x => this.GetRouteParameterValue(x.ToString())))}";
        }

        if (queryParameters != null && queryParameters.Any())
        {
            result += $"?{string.Join("&", queryParameters.Select(x => this.GetQueryParameterValue(x.Key, x.ToString())))}";
        }

        return result;
    }

    private string GetRouteParameterValue(string value) => Uri.EscapeDataString(value);

    private string GetQueryParameterValue(string name, string value) => $"{name}={Uri.EscapeDataString(value)}";
}
