<div align="center">
  <img src="src/Assets/App.png" alt="VoicemeeterOSD" width="88">
  <h1>VoicemeeterOSD</h1>
  <p><strong>Ваш звук. Ваш стиль. Ваш OSD.</strong></p>
  <p>
    <img src="https://img.shields.io/badge/Windows-10%2F11_x64-0078D4?style=flat-square" alt="Windows 10/11 x64">
    <a href="https://github.com/gexoty/VoicemeeterOSD/releases"><img src="https://img.shields.io/github/v/release/gexoty/VoicemeeterOSD?include_prereleases&amp;style=flat-square&amp;label=release" alt="Последний релиз"></a>
    <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-3DA639?style=flat-square" alt="MIT"></a>
    <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square" alt=".NET 10">
    <a href="https://github.com/gexoty/VoicemeeterOSD/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/gexoty/VoicemeeterOSD/ci.yml?branch=main&amp;style=flat-square&amp;label=CI" alt="CI"></a>
  </p>
  <p><a href="README.md">English</a> · <strong>Русский</strong></p>
  <p>
    <a href="https://github.com/gexoty/VoicemeeterOSD/releases">Скачать</a> ·
    <a href="docs/README.md">Документация</a> ·
    <a href="https://github.com/gexoty/VoicemeeterOSD/issues/new/choose">Сообщить о проблеме</a>
  </p>
</div>

## О проекте

**VoicemeeterOSD** — лёгкое нативное приложение для Windows, которое добавляет настраиваемые экранные уведомления для Voicemeeter.

Изменяйте громкость, отключайте микрофон или переключайте состояние аудиоканалов и получайте визуальную обратную связь, не открывая окно микшера. Приложение работает в системном трее, не вмешивается в обработку звука и сохраняет привычный способ управления Voicemeeter.

<p align="center">
  <img src="assets/screenshots/appearance-dark.png" alt="Окно настроек VoicemeeterOSD в тёмной теме" width="1000">
</p>

## Возможности

### 🎨 Пять уникальных стилей OSD

От компактных минималистичных уведомлений до вертикальных индикаторов громкости. Выбирайте оформление под свой рабочий стол.

### 🎛️ Гибкая персонализация

Настраивайте цвета, иконки, размеры, прозрачность, анимации и названия устройств. Оценивайте оформление в живом предпросмотре.

### 🖥️ Ваши мониторы, ваше расположение

Выбирайте конкретные экраны, монитор активного окна или курсора. Настраивайте положение уведомлений для каждого монитора.

### 🔊 Отслеживание аудиоканалов

Следите за изменениями Gain, Mute и названий входов и выходов. Отображайте Gain в децибелах или процентах, включая сбалансированную процентную модель.

### 🌙 Часть вашего рабочего окружения

Светлая, тёмная и системная темы. Русский и английский языки. Автозапуск с Windows и портативные настройки.

## Стили OSD

<table align="center" width="100%">
  <tr>
    <td align="center" valign="middle" width="50%">
      <p><strong>FluentCompact</strong></p>
      <a href="assets/screenshots/fluent-compact.png"><img src="assets/screenshots/fluent-compact.png" alt="FluentCompact OSD" width="160"></a>
    </td>
    <td align="center" valign="middle" width="50%">
      <p><strong>DynamicPill</strong></p>
      <a href="assets/screenshots/dynamic-pill.png"><img src="assets/screenshots/dynamic-pill.png" alt="DynamicPill OSD" width="160"></a>
    </td>
  </tr>
  <tr>
    <td align="center" valign="middle" width="50%">
      <p><strong>UltraMinimal</strong></p>
      <a href="assets/screenshots/ultra-minimal.png"><img src="assets/screenshots/ultra-minimal.png" alt="UltraMinimal OSD" width="160"></a>
    </td>
    <td align="center" valign="middle" width="50%">
      <p><strong>VerticalHud</strong></p>
      <a href="assets/screenshots/vertical-hud.png"><img src="assets/screenshots/vertical-hud.png" alt="VerticalHud OSD" width="160"></a>
    </td>
  </tr>
  <tr>
    <td align="center" valign="middle" colspan="2">
      <p><strong>BorderlessHud</strong></p>
      <a href="assets/screenshots/borderless-hud.png"><img src="assets/screenshots/borderless-hud.png" alt="BorderlessHud OSD" width="160"></a>
    </td>
  </tr>
</table>

## Установка

<p align="center">
  <a href="https://github.com/gexoty/VoicemeeterOSD/releases"><img src="https://img.shields.io/badge/Скачать-Windows_x64-0078D4?style=for-the-badge" alt="Скачать из GitHub Releases"></a>
</p>

Первый публичный релиз **0.1.0** готовится к публикации. После выпуска здесь появятся готовые сборки.

1. После появления релиза скачайте **Setup** или **Portable** из **Releases**.
2. Запустите установщик или распакуйте Portable в удобную папку.
3. Запустите `VoicemeeterOSD.exe`.
4. Откройте настройки двойным щелчком по значку в системном трее.

### Варианты сборки

| Сборка | Описание |
| --- | --- |
| **Setup** | Установка для текущего пользователя. При необходимости предложит скачать .NET 10 Desktop Runtime x64. |
| **Portable** | Всё необходимое включено; настройки хранятся рядом с приложением. |

[Установка, обновление и проверка контрольных сумм →](docs/installation.md)

## Системные требования

- **Windows 10 22H2 x64 (build 19045) или Windows 11 x64**.
- Отдельно установленный **Voicemeeter Standard, Banana или Potato**.
- **.NET 10 Desktop Runtime x64** для Setup; установщик проверит его наличие и предложит установку. Portable уже включает среду выполнения.

## Под капотом

Приложение написано на **C# с использованием WPF, .NET 10** и официального **Voicemeeter Remote API**. Без Electron, перехвата горячих клавиш и обработки аудиопотока: нативное приложение, которое наблюдает за состоянием микшера.

[Подробнее об архитектуре →](docs/architecture.md)

## Разработка

Сообщения об ошибках, идеи и небольшие целевые Pull Request приветствуются. Для сборки из исходников необходим **.NET 10 SDK** на Windows 10/11 x64.

```powershell
git clone https://github.com/gexoty/VoicemeeterOSD.git
cd VoicemeeterOSD

dotnet build VoicemeeterOSD.sln -c Release -p:Platform=x64
```

[Документация](docs/README.md) · [Участие в разработке](CONTRIBUTING.md) · [Безопасность](SECURITY.md)

## Лицензия

Собственный код VoicemeeterOSD распространяется под [лицензией MIT](LICENSE). Сторонние компоненты сохраняют свои условия; см. [уведомления о сторонних компонентах](THIRD-PARTY-NOTICES.md).

Copyright © 2026 gexoty.

---

<div align="center">
  <p>VoicemeeterOSD — независимый сторонний проект, не являющийся официальным продуктом VB-Audio Software.<br>Voicemeeter распространяется под собственной лицензией.</p>
  <p><strong>Сделано с ❤️ — <a href="https://github.com/gexoty">gexoty</a></strong></p>
  <p>Если вам понравился проект, поддержите его звездой ⭐</p>
</div>
