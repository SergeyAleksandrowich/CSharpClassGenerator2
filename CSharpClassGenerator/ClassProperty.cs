namespace CSharpClassGenerator
{
    /// <summary>
    /// Класс, представляющий свойство генерируемого C# класса.
    /// Демонстрирует инкапсуляцию данных.
    /// </summary>
    public class ClassProperty
    {
        /// <summary>
        /// Имя свойства (например, "FirstName")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Тип свойства (например, "string", "int")
        /// </summary>
        public string Type { get; set; } = "string";

        /// <summary>
        /// Модификатор доступа (public, private и т.д.)
        /// </summary>
        public string Modifier { get; set; } = "public";

        /// <summary>
        /// Признак nullable типа (добавляет "?" к типу)
        /// </summary>
        public bool IsNullable { get; set; } = false;

        /// <summary>
        /// Переопределение ToString для удобного отображения в интерфейсе
        /// Демонстрирует полиморфизм
        /// </summary>
        public override string ToString()
        {
            string type = IsNullable ? Type + "?" : Type;
            return $"{Modifier} {Name} : {type}";
        }
    }
}
