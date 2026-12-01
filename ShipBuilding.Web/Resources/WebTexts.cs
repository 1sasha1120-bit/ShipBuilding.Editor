using static ShipBuilding.Settings.UiSettings;

namespace ShipBuilding.Web.Resources
{
    public static class WebTexts
    {
        // Загальний макет сторінки
        public const string ToggleNavigationCaption = "Показати меню";
        public const string EmptyValue = "—";

        // Головна сторінка (dashboard)
        public const string HomePageCaption = "Головна";
        public const string DashboardSubtitle = "Зведена інформація";
        public const string NoBudgetsMessage = "Жоден проєкт не має бюджету";
        public const string AllProjectsHaveShipsMessage = "Для кожного проєкту вже є судна";
        public const string NoShipsMessage = "Суден ще немає";
        public const string NoShipyardsMessage = "Заводів ще немає";
        public const string NoLaunchedShipsMessage = "Немає суден з датою спуску";

        // Перегляд довідників і реєстрів з головної сторінки (без редагування)
        public const string BrowseSubtitle = "Перегляд";

        // Пагінація
        public const string PaginationCaption = "Сторінки";
        public const string PreviousPageCaption = "Попередня сторінка";
        public const string NextPageCaption = "Наступна сторінка";
        public const string ShownRecordsFormat = "Записи {0}–{1} з {2}";

        // Адмін-панель
        public const string AdminPanelCaption = "Адмін-панель";
        public const string AdminPanelSubtitle = "Редагування довідників і реєстрів";
        public const string TypeOfShipsDescription = "Ієрархія та класифікація";
        public const string ShipyardsDescription = "Суднобудівні підприємства";
        public const string ProjectsDescription = "Проєкти суден і бюджети";
        public const string ShipsDescription = "Реєстр суден";

        // Кнопки та посилання
        public const string CreateCaption = "Створити";
        public const string SaveCaption = "Зберегти";
        public const string EditCaption = "Редагувати";
        public const string DeleteCaption = "Видалити";
        public const string ConfirmDeleteCaption = "Так, видалити";
        public const string DetailsCaption = "Деталі";
        public const string CancelCaption = "Скасувати";
        public const string SearchCaption = "Пошук";
        public const string ClearCaption = "Очистити";
        public const string BackToListCaption = "← Назад до списку";
        public const string BackToHomeCaption = $"← {HomePageCaption}";
        public const string BackToAdminCaption = $"← {AdminPanelCaption}";
        public const string CreateFirstCaption = "Створити перший →";
        public const string ExpandAllCaption = "Розгорнути всі";
        public const string CollapseAllCaption = "Згорнути всі";
        public const string TypesHierarchyCaption = "Ієрархія типів:";

        // Фільтри: межі діапазону
        public const string RangeFromCaption = "від";
        public const string RangeToCaption = "до";

        // Пункти випадаючих списків
        public const string SelectShipyardOption = "— Оберіть завод —";
        public const string SelectTypeOfShipOption = "— Оберіть тип —";
        public const string NoProjectOption = "— Без проєкту —";
        public const string NoParentOption = "— Без типу вищого рівня —";
        public const string AllShipyardsOption = "— Всі заводи —";
        public const string AllTypesOfShipsOption = "— Всі типи суден —";

        // Підзаголовки сторінок
        public const string FillFormSubtitle = "Заповніть поля та збережіть";
        public const string DetailsSubtitle = "детальна інформація";
        public const string ShipDetailsSubtitle = $"{ShipCaption} · {DetailsSubtitle}";
        public const string ShipyardDetailsSubtitle = $"{ShipyardCaption} · {DetailsSubtitle}";
        public const string TypeOfShipDetailsSubtitle = $"{TypeOfShipCaption} · {DetailsSubtitle}";
        public const string ProjectDetailsSubtitle = $"{ProjectCaption} · {DetailsSubtitle}";

        // Заголовки сторінок створення / редагування / видалення (вони ж — заголовки вкладок браузера)
        public const string NewShipHeader = "Нове судно";
        public const string NewShipyardHeader = "Новий завод";
        public const string NewTypeOfShipHeader = "Новий тип судна";
        public const string NewProjectHeader = "Новий проєкт судна";

        public const string EditShipHeader = "Редагування судна";
        public const string EditShipyardHeader = "Редагування заводу";
        public const string EditTypeOfShipHeader = "Редагування типу судна";
        public const string EditProjectHeader = "Редагування проєкту";

        public const string DeleteShipHeader = "Видалення судна";
        public const string DeleteShipyardHeader = "Видалення заводу";
        public const string DeleteTypeOfShipHeader = "Видалення типу судна";
        public const string DeleteProjectHeader = "Видалення проєкту";

        public const string DeleteWarningMessage = "Цю дію неможливо скасувати. Запис буде видалено назавжди.";

        // Порожні списки
        public const string NoRecordsMessage = "Записів ще немає";
        public const string NothingFoundMessage = "Нічого не знайдено";

        // Сторінка помилки
        public const string ErrorPageTitle = "Помилка";
        public const string ErrorPageMessage = "Під час обробки запиту сталася помилка.";
        public const string RequestIdCaption = "Ідентифікатор запиту:";
        public const string DevelopmentModeHeader = "Режим розробки";
        public const string DevelopmentModeHint =
            "Щоб побачити докладні відомості про помилку, запустіть застосунок у середовищі Development " +
            "(змінна середовища ASPNETCORE_ENVIRONMENT=Development). Не вмикайте цей режим на робочому " +
            "сервері: користувачі можуть побачити службові дані з винятків.";
    }
}
