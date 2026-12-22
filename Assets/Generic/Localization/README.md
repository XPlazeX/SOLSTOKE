`LocalizedString` хранит ключ локализации и получает перевод при чтении `Value`,
вызове `ToString()` или неявном преобразовании в `string`.
В инспекторе это обычное однострочное поле для ключа, без раскрывающегося объекта.

```csharp
using UnityEngine;
using UnityEngine.UI;

public class LocalizedNameExample : MonoBehaviour
{
    [SerializeField] private LocalizedString displayName;
    [SerializeField] private Text label;

    private void OnEnable()
    {
        label.text = displayName; // Или displayName.Value.
    }
}
```

В поле `displayName` укажи `Dialogues/Null-1/FIRST_DIALOGUE`.
Последняя часть после `/` — код строки, всё до неё — путь к таблице.
Для русского языка файл находится здесь:

```text
Assets/Resources/Localization/RU/Dialogues/Null-1.txt
```

Для английского нужен такой же файл в `Localization/EN`.
Язык определяется через `PlayerPrefs.GetString("Language", "RU")`, как в `TextLoader`.
В ключе не нужны `Localization/`, код языка и расширение файла.
Используй `/` и соблюдай регистр имён таблиц и кодов.

Пример содержимого UTF-8 `.txt`:

```text
# Комментарий занимает отдельную строку
FIRST_DIALOGUE=Итак, что теперь?\nПродолжаем путь.
FORMULA=2 + 2 = 4
EMPTY=
```

Поддерживаются `\n` (перенос строки), `\r`, `\t`, `\\` (обратная косая черта)
и `\"` (кавычка). Обычные кавычки можно писать и без экранирования.
Для буквального текста `\n` напиши `\\n`. Неизвестные escape-последовательности
сохраняются как есть. Пробелы в значении сохраняются; вокруг кода — удаляются.
Пустые строки и комментарии с `#` пропускаются. Значение может содержать `=`.
При повторении кода используется последнее значение и выводится предупреждение.
Ошибочная строка пропускается с указанием файла и номера строки.

Существующий `RU/Modules.txt` уже подходит для этой системы:
ключи `Modules/DEBUG_NAME` и `Modules/DEBUG_DESCRIPTION` сейчас возвращают пустые строки.
Старые CSV-таблицы остаются в формате для `TextLoader`; для новых ключей нужен `CODE=значение`.

Таблица загружается через `Resources.Load<TextAsset>` только при первом обращении.
Она разбирается один раз, после чего исходный `TextAsset` выгружается.
Экземпляр `LocalizedString` также кеширует найденную строку. Чтение проверяет текущий язык;
при его смене таблицы прежнего языка освобождаются, и следующее чтение получает новый перевод.
Нет компонентов с `Update`, обхода сцен или дополнительных пакетов.

Уже присвоенный `label.text` нужно присвоить повторно после смены языка: он хранит готовую строку.
Получай перевод при обновлении интерфейса, а не каждый кадр.
`LocalizedString` использует Unity API, поэтому обращайся к `Value` из главного потока,
например в `Awake` / `OnEnable`, а не из конструктора или callback сериализации.

Если файл или код отсутствует, возвращается исходный ключ и выводится предупреждение
один раз до смены языка или очистки кеша. Пустой ключ возвращает пустую строку.
Для ручного освобождения кеша или перечитывания изменённого файла:

```csharp
LocalizedString.ClearCache();
```

Из кода можно создавать и менять ссылки:

```csharp
var text = new LocalizedString("Modules/DEBUG_NAME");
string translated = text.Value;
text.Key = "Modules/DEBUG_DESCRIPTION";
```

Механизм однострочного поля основан на Unity
[PropertyDrawer](https://docs.unity3d.com/2019.4/Documentation/ScriptReference/PropertyDrawer.html).
Правила путей соответствуют
[Resources.Load](https://docs.unity3d.com/2019.4/Documentation/ScriptReference/Resources.Load.html).
