namespace ShipBuilding.Web.Resources
{
    public static class WebMessages
    {
        // Повідомлення валідації (шаблони DataAnnotations:
        // {0} - назва поля; StringLength: {1} - макс., {2} - мін.; Range: {1} - мін., {2} - макс.)
        public const string RequiredFieldMessage = "Потрібно заповнити поле '{0}'";
        public const string RequiredSelectionMessage = "Потрібно обрати '{0}'";
        public const string StringLengthMessage = "Поле '{0}' повинно містити від {2} до {1} символів";
        public const string RangeMessage = "Поле '{0}' повинно бути в межах від {1} до {2}";
        public const string NonNegativeMessage = "Поле '{0}' не може бути від'ємним";
        public const string FutureDateMessage = "Поле '{0}' не може містити дату з майбутнього";
        public const string ProjectCodeErrorMessage = "Формат: SP-РРРР-НН (напр. SP-2024-001)";

        // Результати CRUD-операцій
        private const string CreatedMessageTemplate = "додано";
        private const string UpdatedMessageTemplate = "змінено";
        private const string DeletedMessageTemplate = "видалено";
        private const string NotFoundMessageTemplate = "відсутні у сховищі";
        private const string CreatingErrorMessageTemplate = "Помилка створення запису про";
        private const string UpdatingErrorMessageTemplate = "Помилка редагування запису про";
        private const string DataMessageTemplate = "Дані про";

        public static string CreatedMessage(string entityCaption, string? key) =>
            $"{DataMessageTemplate} {entityCaption.ToLower()} \"{key}\" {CreatedMessageTemplate}";

        public static string UpdatedMessage(string entityCaption, string? key) =>
            $"{DataMessageTemplate} {entityCaption.ToLower()} \"{key}\" {UpdatedMessageTemplate}";

        public static string DeletedMessage(string entityCaption, string? key) =>
            $"{DataMessageTemplate} {entityCaption.ToLower()} \"{key}\" {DeletedMessageTemplate}";

        public static string NotFoundMessage(string entityCaption, object? id) =>
            $"{DataMessageTemplate} {entityCaption.ToLower()} \"{id}\" {NotFoundMessageTemplate}";

        public static string CreatingErrorMessage(string entityCaption, string error) =>
            $"{CreatingErrorMessageTemplate} {entityCaption.ToLower()}: {error}";

        public static string UpdatingErrorMessage(string entityCaption, string error) =>
            $"{UpdatingErrorMessageTemplate} {entityCaption.ToLower()}: {error}";
    }
}
