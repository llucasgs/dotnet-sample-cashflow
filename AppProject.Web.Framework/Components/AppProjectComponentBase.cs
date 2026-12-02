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

}
