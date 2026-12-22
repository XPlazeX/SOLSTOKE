RR перенесён из Eternity-Space-2 и адаптирован для Unity 2019.4 / C# 7.3.

GameSessionLoader начинает сессию через `RR.Initialize()`. Тикер RRTicker создаётся автоматически, сохраняется между сценами и вызывает `RR.Tick(Time.deltaTime)` один раз за кадр. По умолчанию временные модификаторы останавливаются на паузе. У тикера также есть настройка `useUnscaledTime`.

Начальные значения находятся в `Assets/Resources/RuntimeStats/Defaults.asset` и автоматически загружаются RR. Сохранены все прежние значения ShipStats из BEACONFALL. Пропущенные записи в пользовательском asset получают значения из RuntimeStatDefaults. Для отдельной конфигурации можно передать asset в `RR.Initialize(asset)` или в RRBootstrap. Явно переданная конфигурация сохраняется при последующих вызовах `RR.Initialize()` в пределах запуска игры.

```csharp
float aggression = RR.Get(RuntimeStat.EnemyAggresionMultiplier);
float damageMultiplier = RR.RuntimeValue.DeviceDamageMultiplier;

// Постоянные изменения текущей сессии.
RR.Add(RuntimeStat.MainWeaponFlatSpread, 2f);
RR.Mul(RuntimeStat.DeviceDamageMultiplier, 1.5f);

// Временный множитель на 5 секунд.
int modifier = RR.AddTimedModifier(
    RuntimeStat.DeviceDamageMultiplier, RR.ModifierMode.Multiply, 2f, 5f);
RR.RemoveTimedModifier(modifier);
```

Временные модификаторы применяются в порядке Add, Multiply, Override. Для Override выигрывает больший `order`, при равенстве — добавленный позже. `Set`, `Add` и `Mul` меняют постоянную часть значения, поэтому окончание бафа сохраняет улучшения модулей. Нулевая или отрицательная длительность, как в исходном API, применяет постоянное изменение и возвращает `-1`.

`Reset` и `ResetGroup` возвращают постоянную часть к базовым значениям, сохраняя активные временные модификаторы. `ClearTimedModifiers` и `ClearAllTimedModifiers` снимают временные эффекты, сохраняя постоянные изменения. `Initialize` начинает новую сессию с начальными значениями и очищает временные эффекты и динамические статы. Подписчики получают обновлённые значения через `RR.StatChanged`.

ShipStats оставлен как совместимый интерфейс для существующих строковых имён в префабах. Он использует хранилище RR и передаёт уведомления старым подписчикам. Имена `FlatSpread` и `MovementForesightAddition` соответствуют `MainWeaponFlatSpread` и `EnemyForesightAddition`. `ShipStats.AddNewStat` регистрирует дополнительное имя в RR на время сессии.

Исходные числовые значения RuntimeStat сохранены. Новые элементы enum следует добавлять в конец, чтобы существующие assets продолжали ссылаться на правильные параметры.
