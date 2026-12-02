using System;

namespace AppProject.Web.Constants;

public class AppProjectConstants
{
    public const string ProjectName = "CashFlow";

    public const string LocalStorageKeyPrefix = $"{ProjectName}";

    public const string LanguageLocalStorageKey = $"{LocalStorageKeyPrefix}Language";

    public const string DefaultLanguage = "pt-BR";
}
