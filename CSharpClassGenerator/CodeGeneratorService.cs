using System;
using System.Text;

namespace CSharpClassGenerator
{
    /// <summary>
    /// Сервис генерации C# кода класса.
    /// Реализует принцип единственной ответственности (SRP).
    /// </summary>
    public class CodeGeneratorService
    {
        /// <summary>
        /// Генерирует полный код C# класса на основе модели.
        /// </summary>
        /// <param name="model">Модель класса</param>
        /// <returns>Строка с готовым кодом</returns>
        public string GenerateCode(ClassModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            var sb = new StringBuilder();

            // Заголовок
            sb.AppendLine("// Автоматически сгенерированный класс");
            sb.AppendLine($"// Дата генерации: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine($"namespace {model.Namespace};");
            sb.AppendLine();
            sb.AppendLine($"public class {model.ClassName}");
            sb.AppendLine("{");

            // Приватные поля
            foreach (var prop in model.Properties)
            {
                string fieldName = "_" + char.ToLower(prop.Name[0]) + prop.Name.Substring(1);
                string fullType = prop.IsNullable ? prop.Type + "?" : prop.Type;
                sb.AppendLine($"    private {fullType} {fieldName};");
            }

            sb.AppendLine();

            // Конструктор
            sb.Append($"    public {model.ClassName}(");
            var paramsList = model.Properties.Select(p =>
            {
                string fullType = p.IsNullable ? p.Type + "?" : p.Type;
                string paramName = char.ToLower(p.Name[0]) + p.Name.Substring(1);
                return $"{fullType} {paramName}";
            });
            sb.AppendLine(string.Join(", ", paramsList) + ")");
            sb.AppendLine("    {");
            foreach (var prop in model.Properties)
            {
                string fieldName = "_" + char.ToLower(prop.Name[0]) + prop.Name.Substring(1);
                string paramName = char.ToLower(prop.Name[0]) + prop.Name.Substring(1);
                sb.AppendLine($"        {fieldName} = {paramName};");
            }
            sb.AppendLine("    }");

            sb.AppendLine();

            // Свойства
            foreach (var prop in model.Properties)
            {
                string fieldName = "_" + char.ToLower(prop.Name[0]) + prop.Name.Substring(1);
                string fullType = prop.IsNullable ? prop.Type + "?" : prop.Type;
                sb.AppendLine($"    {prop.Modifier} {fullType} {prop.Name}");
                sb.AppendLine("    {");
                sb.AppendLine($"        get => {fieldName};");
                sb.AppendLine($"        init => {fieldName} = value;");
                sb.AppendLine("    }");
                sb.AppendLine();
            }

            // ToString
            if (model.GenerateToString)
            {
                sb.AppendLine("    public override string ToString()");
                sb.AppendLine("    {");
                sb.Append("        return $\"");
                var props = model.Properties.Select(p => $"{p.Name}: {{{p.Name}}}");
                sb.AppendLine(string.Join(" | ", props) + "\";");
                sb.AppendLine("    }");
                sb.AppendLine();
            }

            // Equals и GetHashCode
            if (model.GenerateEquals)
            {
                sb.AppendLine("    public override bool Equals(object? obj)");
                sb.AppendLine("    {");
                sb.AppendLine("        return obj is " + model.ClassName + " other &&");
                var equals = model.Properties.Select(p => $"{p.Name} == other.{p.Name}");
                sb.AppendLine("            " + string.Join(" &&\n            ", equals) + ";");
                sb.AppendLine("    }");
                sb.AppendLine();
                sb.AppendLine("    public override int GetHashCode()");
                sb.AppendLine("    {");
                sb.AppendLine("        return HashCode.Combine(" + string.Join(", ", model.Properties.Select(p => p.Name)) + ");");
                sb.AppendLine("    }");
            }

            sb.AppendLine("}");
            return sb.ToString();
        }
    }
}

