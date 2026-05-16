namespace WarehouseCore.Services
{
    internal static class ServiceMessages
    {
        public const string OrganizationNotFound = "Организация не найдена";
        public const string OrganizationNameExists = "Организация с таким названием уже существует";
        public const string OrganizationNameRequired = "Введите наименование организации";
        public const string WarehouseNotFound = "Склад не найден";
        public const string WarehouseNameExists = "Склад с таким названием уже существует";
        public const string WarehouseNameRequired = "Введите наименование склада";
        public const string ProductNotFound = "Товар не найден";
        public const string ProductNameRequired = "Введите наименование товара";
        public const string ProductArticleRequired = "Введите артикул товара";
        public const string ProductArticleExists = "Товар с таким артикулом уже существует";
        public const string QuantityMustBePositive = "Количество должно быть больше нуля";
        public const string ProductQuantityNotEnough = "Недостаточно товара на складе";
        public const string PriceMustBePositive = "Цена должна быть больше нуля";
        public const string ProductQuantityCannotBeNegative = "Остаток не может быть меньше нуля";
        public const string DiscountRange = "Скидка должна быть от 0 до 100";
        public const string CategoryNotFound = "Категория не найдена";
        public const string ManufacturerNotFound = "Производитель не найден";
        public const string SupplierNotFound = "Поставщик не найден";
        public const string ImportFileRequired = "Выберите файл для импорта";
        public const string ImportFileNotFound = "Файл импорта не найден";
        public const string ImportLineInvalid = "Строка CSV должна содержать колонки: Артикул;Наименование;Категория;Производитель;Поставщик;Цена;Остаток;Скидка;Фото";
        public const string ImportDirectoryNameRequired = "В CSV не заполнен справочник товара";
        public const string ImportNumberInvalid = "В CSV указано некорректное числовое значение";
    }
}
