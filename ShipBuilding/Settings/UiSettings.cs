namespace ShipBuilding.Settings
{
    // Назви предметної області, сутностей та їхніх атрибутів.
    // Решта підписів: UiSettings.Statuses.cs, UiSettings.Dashboard.cs, UiSettings.Messages.cs
    public static partial class UiSettings
    {
        // Предметна область
        public const string SubjectAreaTitle = "ПО \"Суднобудування\"";
        public const string ShortSubjectAreaTitle = "Суднобудування";

        // Сутності
        public const string ShipCaption = "Судно";
        public const string ShipyardCaption = "Завод";
        public const string TypeOfShipCaption = "Тип судна";
        public const string ProjectCaption = "Проєкт судна";
        public const string ShipsHeader = "Судна";
        public const string ShipyardsHeader = "Заводи";
        public const string TypeOfShipsHeader = "Типи суден";
        public const string ProjectsHeader = "Проєкти суден";

        // Спільні атрибути
        public const string IdCaption = "№";
        public const string NameCaption = "Назва";
        public const string DescriptionCaption = "Опис";

        // Судна
        public const string RegistrationNumberCaption = "Реєстраційний номер IMO";
        public const string LaunchDateCaption = "Дата спуску на воду";
        public const string StatusCaption = "Статус";
        public const string HeightCaption = "Висота, м";
        public const string WidthCaption = "Ширина, м";
        public const string LengthCaption = "Довжина, м";

        // Суднобудівні заводи
        public const string CountryNameCaption = "Країна";
        public const string YearOfFoundedCaption = "Рік заснування";
        public const string NumberOfDocksCaption = "Кількість доків";
        public const string CapacityPerYearCaption = "Річна потужність, т";

        // Типи суден
        public const string ParentCaption = "Тип вищого рівня";
        public const string TypeCodeCaption = "Код типу";

        // Проєкти суден
        public const string ProjectCodeCaption = "Код проєкту";
        public const string BudgetCaption = "Бюджет";
    }
}
