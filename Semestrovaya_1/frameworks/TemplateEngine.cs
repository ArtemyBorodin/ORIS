using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

public class TemplateEngine
{
    public static string Render(string template, object model)
    {
        template = ProcessLoops(template, model);

        template = ProcessVariables(template, model);

        return template;
    }

    private static string ProcessVariables(string template, object model)
    {
        if (model == null) return template;

        return Regex.Replace(template, @"\{\{\s*(.+?)\s*\}\}", match =>
        {
            string propertyName = match.Groups[1].Value;
            var prop = model.GetType().GetProperty(propertyName);

            if (prop != null)
            {
                var value = prop.GetValue(model);
                return value?.ToString() ?? "";
            }
            return match.Value;
        });
    }

    private static string ProcessLoops(string template, object model)
    {
        if (model == null) return template;

        return Regex.Replace(template,
            @"\{%\s*for\s+(\w+)\s+in\s+(\w+)\s*%\}(.*?)\{%\s*endfor\s*%\}",
            match =>
            {
                string itemName = match.Groups[1].Value;
                string collectionName = match.Groups[2].Value;
                string innerTemplate = match.Groups[3].Value;

                var prop = model.GetType().GetProperty(collectionName);
                if (prop == null) return "";

                var collection = prop.GetValue(model) as IEnumerable;
                if (collection == null) return "";

                StringBuilder sb = new StringBuilder();
                foreach (var item in collection)
                {
                    if (item is string strItem)
                    {
                        sb.Append(innerTemplate.Replace("{{ " + itemName + " }}", strItem));
                    }
                    else
                    {
                        sb.Append(ProcessVariables(innerTemplate, item));
                    }
                }
                return sb.ToString();
            }, RegexOptions.Singleline);
    }
}

