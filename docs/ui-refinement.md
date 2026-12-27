> Historical development report retained from the supplied directory. Counts, paths and observations below describe earlier work, not the current release validation. Raw local logs/builds mentioned below are excluded from publication.

# Обновление оформления

Пять шаблонов: FluentCompact, DynamicPill, UltraMinimal, VerticalHud, BorderlessHud. XAML DataTemplate находятся в OsdTemplates.xaml; OsdPresentation содержит общую модель данных. OsdView одинаково используется настоящими окнами, галереей и предпросмотром. Бизнес-логика мониторинга не дублируется.

Откройте «Внешний вид → Шаблоны и содержимое». Выберите карточку, задайте параметры и нажмите Apply, затем сохраните основные настройки. Ползунок имитирует Gain; Mute и Multiple изменяют только предпросмотр. Кнопка Reset возвращает адаптивные настройки выбранного шаблона. Столбец Style правил позволяет переопределить глобальный стиль; пустое значение использует глобальный.

Новый объект Visual хранит флаги ShowTitle/Technical/Icon/Value/Bar/MuteText/Background/Border/Shadow, отдельные BackgroundOpacity и ContentOpacity, Padding, IconSize, FontSize, BarThickness, MinWidth/MaxWidth, Radius, Gap, HorizontalGroup, LatestOnly, ActiveColor и MutedColor. Окно подстраивается под содержимое; техническая подпись выключена по умолчанию. Color правила переопределяет активный цвет; для общего цвета оставьте Color пустым. Mute использует MutedColor. Headphones, Speaker и Microphone — векторные глифы Segoe MDL2 Assets; выключенный микрофон перечёркнут отдельным Path.

При загрузке старого JSON без Visual прежние Opacity/Radius/Width мигрируют в BackgroundOpacity/Radius/MaxWidth; содержимое получает opacity=1. Остальные настройки и правила сохраняются. Старые поля оставлены для совместимости и больше не управляют общей непрозрачностью окна.

Группы используют фактические размеры окон. Поддерживаются строки и столбцы, перенос в следующую строку/столбец и отступ от границы рабочей области. При исчерпании свободной рабочей области лишние окна закрываются вместо наложения. Позиции перестраиваются за 150 мс; таймер перестроения останавливается после анимации и при закрытии. LatestOnly закрывает другие параметры, не создавая дубль для текущего.

Рендер-проверки создаются командой --visual-test: Gain −60/+12 dB, Mute/Unmute, длинное название, пять стилей при 96/144/192 DPI. Это WPF render-target проверки, не доказательство работы на физических мониторах с разным DPI. Реальный состав мониторов и отключение кабеля в этом обновлении не тестировались.
