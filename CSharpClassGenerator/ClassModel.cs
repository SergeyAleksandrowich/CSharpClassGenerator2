using System.Collections.Generic;

namespace CSharpClassGenerator
{
    /// <summary>
    /// Модель данных для генерируемого класса.
    /// Содержит всю информацию, необходимую для генерации кода.
    /// </summary>
    public class ClassModel
    {
        /// <summary>
        /// Пространство имён (namespace)
        /// </summary>
        public string Namespace { get; set; } = "MyApp.Models";

        /// <summary>
        /// Имя класса
        /// </summary>
        public string ClassName { get; set; } = "MyClass";

        /// <summary>
        /// Список свойств класса (агрегация)
        /// </summary>
        public List<ClassProperty> Properties { get; set; } = new List<ClassProperty>();

        /// <summary>
        /// Генерировать метод ToString()
        /// </summary>
        public bool GenerateToString { get; set; } = true;

        /// <summary>
        /// Генерировать методы Equals() и GetHashCode()
        /// </summary>
        public bool GenerateEquals { get; set; } = false;
    }
}
