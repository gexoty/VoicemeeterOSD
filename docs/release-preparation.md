> Historical release preparation report. The current two-package pipeline, automatic versions and Windows 10/11 target supersede the distribution/version details below; see [builds and delivery](build-and-release.md) and [current validation](cicd-validation.md).

# Подготовка публичного релиза

Состояние: подготовлено локально для `gexoty/VoicemeeterOSD`. Ничего не отправлено
на GitHub. Рекомендованная и заданная пользователем версия — **0.1.0**.

## Структура для публикации

```text
VoicemeeterOSD/
├── .github/
│   ├── workflows/{ci,release}.yml
│   ├── ISSUE_TEMPLATE/{bug_report,feature_request,config}.yml
│   └── pull_request_template.md
├── src/
│   ├── VoicemeeterOSD.csproj
│   ├── *.cs, App.xaml, OsdTemplates.xaml, app.manifest
│   ├── Assets/{App.ico,App.png}
│   └── Themes/Controls.xaml
├── tests/{VoicemeeterOSD.Tests.csproj,Program.cs,FakeNative.cs}
├── tools/IconBuilder/{IconBuilder.csproj,Program.cs}
├── assets/screenshots/appearance-dark.png
├── docs/                         # архитектура, настройки, проверки и история разработки
├── .editorconfig
├── .gitattributes
├── .gitignore
├── global.json
├── build.ps1
├── test-lifecycle.ps1
├── VoicemeeterOSD.sln
├── README.md
├── README.ru.md
├── LICENSE
├── THIRD-PARTY-NOTICES.md
├── CHANGELOG.md
├── CONTRIBUTING.md
└── SECURITY.md
```

Существующий плоский `src/` сохранён: дополнительный уровень `src/VoicemeeterOSD/`
не даёт преимущества и потребовал бы менять ссылки тестов, solution и скриптов.
Пустые папки и фиктивные тесты не создавались. Генератор иконки сохранён.

## Git и локальные файлы

Изначально `.git` отсутствовал: истории и настроенного remote не было. По прямому
уточнению пользователя создан локальный репозиторий с веткой `main`, origin —
`https://github.com/gexoty/VoicemeeterOSD.git`. Коммитов и тегов нет.
Глобальные настройки Git не изменялись. В среде проверки использовался разовый
параметр `safe.directory` из-за владельца папки; это не записано в конфигурацию.

Ничего не удалялось и не перемещалось. Существующие `.dotnet/`, `.cli/`, `sdk.zip`,
`dotnet-install.ps1`, `artifacts/`, `bin/`, `obj/`, JSONL, локальные результаты и
lifecycle CSV сохранены на диске и исключены из Git. В старых JSONL обнаружены
абсолютные пути и сведения о процессах; они не входят в публичный набор.
Старые инженерные отчёты отмечены как исторические, без объявления их результатов
новыми проверками. Иллюстрация интерфейса скопирована из существующего снимка и
явно подписана как снимок разработки.

## Лицензионный аудит

- Собственный код: стандартная MIT, `Copyright (c) 2026 gexoty`.
- Прямых и транзитивных NuGet-пакетов приложения и тестов нет; это подтверждено
  командой `dotnet list ... package --include-transitive --no-restore` и анализом проектов.
- .NET/WPF/WinForms — компоненты Microsoft. Self-contained/portable содержат
  LICENSE и THIRD-PARTY-NOTICES из точно разрешённых runtime-пакетов, в `licenses/`.
- SDK Voicemeeter использует **MIT с дополнительным ограничением**: созданное
  приложение должно взаимодействовать с Remote API. Это не стандартная MIT.
  Уведомление Vincent Burel сохранено отдельно; корневая MIT не перелицензирует SDK.
- Официальная PDF, редакция SEP 2026 / X.1.2.9, страницы 5–7, разрешает использование
  API в open-source и коммерческих проектах, отдельно от лицензии Voicemeeter.
  Приложение загружает DLL из пользовательской установки. DLL, заголовок SDK,
  примеры SDK и установщики VB-Audio не включены в исходники или ZIP.
- Иконки приложения имеют процедурный генератор в `tools/IconBuilder`; иконки
  устройств заданы геометрией и системными глифами. Шрифты Segoe UI/MDL2 не копируются.
- Скопированная сторонняя реализация или конфликтующая лицензия не обнаружены.
  Однако без истории невозможно независимо подтвердить происхождение каждого
  фрагмента и изображения: перед публичным распространением владелец должен
  подтвердить права на переданные исходники и ресурсы. Уведомление SDK сохранено
  консервативно, без объявления всех исходников производными от него.

Источники: [SDK](https://github.com/vburel2018/Voicemeeter-SDK),
[лицензия SDK](https://github.com/vburel2018/Voicemeeter-SDK/blob/main/LICENSE),
[Remote API](https://download.vb-audio.com/Download_CABLE/VoicemeeterRemoteAPI.pdf),
[лицензирование продуктов](https://vb-audio.com/Services/licensing.htm).

## Версии и автоматизация

Первоначально проект получал SDK-версию 1.0.0 по умолчанию, а About показывал 1.0.
По уточнению пользователя установлена 0.1.0 в приложении, About и вспомогательных
проектах. AssemblyVersion/FileVersion — 0.1.0.0, InformationalVersion — 0.1.0.
Публичная история релизов не выдумывалась: CHANGELOG содержит только Unreleased.

CI: Windows runner, .NET 10, restore, Release x64 и существующие консольные проверки.
Release: тег `vX.Y.Z` или `vX.Y.Z-prerelease`, проверка совпадения метаданных,
проверки/публикация, три ZIP, SHA-256 и GitHub Release. Числовые prerelease-части
с ведущими нулями отклоняются; prerelease не помечается стабильным Latest.
Для будущего prerelease Version/InformationalVersion должны содержать суффикс,
а AssemblyVersion/FileVersion сохранять числовые четыре компонента.

Разрешения CI — contents:read; запись разрешена только release job. Credentials
checkout не сохраняются. Команды получения метаданных не подставляют содержимое
тега в исполняемый код. Для WPF явно отключены trimming/AOT, сохранена публикация
framework-dependent, self-contained и portable. Скрипт отказывается публиковать
в уже существующий OutputRoot, чтобы старые файлы не попали в архив.
Конфигурации Actions проверены локально; удалённые запуски ещё не выполнялись.

## Проверки и ограничения

- SDK среды: 10.0.405. Принудительное восстановление solution прошло.
- Release x64: успешно, 0 ошибок и 0 предупреждений при сборке solution.
- Чистая копия всех 97 публикуемых файлов (без bin/obj, SDK и кэша проекта)
  повторно прошла restore, Release x64 без предупреждений и 40/40 тестов.
- Валидатор тега из workflow исполнен локально: v0.1.0 принят,
  v0.1.0-01 отклонён как недопустимый prerelease.
- Существующие автономные тесты: **40/40**, включая баланс сессий, отсутствие
  повторного Login при имитации отключений, цвета, конфигурацию и модели Gain.
- Публикация трёх вариантов и создание ZIP/SHA256: успешно. При self-contained
  restore получено **NU1900**: сервер данных об уязвимостях NuGet недоступен.
  Предупреждение не подавлялось. Аудит по онлайн-базе уязвимостей не завершён;
  runtime-пакеты были доступны из локального кэша. Полностью пустой онлайн-кэш
  в этой среде не проверен.
- В ZIP нет VB-Audio DLL/установщиков, PDB, пользовательских настроек, логов и
  диагностических файлов; ресурсы и лицензионные уведомления присутствуют.
- Реальная API-проверка: Potato, edition=3, version=3.1.1.9, Dirty=0; чтение
  Bus[0].Gain прошло. Журнал: один Login=0, один Logout=0, затем DllFreed.
  Параметры микшера не записывались.
- Новый portable EXE прошёл `--smoke`: создание окна, объединение событий,
  NOACTIVATE/TOOLWINDOW/TRANSPARENT и expiry; exit=0.
- Действующий пользовательский экземпляр OSD оставлен работающим. Настройки Windows
  и Voicemeeter не изменялись. Voicemeeter не перезапускался: реальная проверка
  stop/restart остаётся ручной, поскольку прерывает аудио. Fake-проверка не заменяет её.
- YAML и PowerShell проверены синтаксически; внутренние Markdown-ссылки и публичный
  набор файлов проверены локально. Полного удалённого прогона GitHub Actions ещё нет.
- Криптографические суммы проверяют целостность ZIP, но не удостоверяют издателя.
  Подпись EXE отсутствует. Runtime-производительность и все редакции Voicemeeter
  в этой подготовке отдельно не измерялись и не проверялись.

Новые ZIP находятся в `artifacts/public-release/`. Свежие smoke и API журналы
также находятся под `artifacts/` и не включены в исходники или готовые ZIP.

## Первая публикация — команды для пользователя

Локальная инициализация и origin уже настроены. Следующие команды **не выполнялись**.
Перед commit проверьте весь staged diff, лицензии и состав файлов:

```powershell
git status --short --untracked-files=all
git add --all
git diff --cached --stat
git diff --cached --check
git diff --cached
git commit -m "Prepare VoicemeeterOSD 0.1.0 for public release"
git push -u origin main
```

После успешного CI, проверки прав и ручной проверки реального перезапуска микшера:

```powershell
git tag -a v0.1.0 -m "VoicemeeterOSD 0.1.0"
git push origin v0.1.0
```

Отправка тега автоматически запустит создание GitHub Release и публикацию архивов.
Для этих команд, коммита, тега и любой отправки требуется отдельное решение
пользователя; агент ничего из этого не выполнил. Включение private vulnerability
reporting и выбор публичного канала связи также оставлены владельцу; настройки
GitHub не менялись. Перезапуск микшера для ручного теста нужно согласовать отдельно.

## Перечень файлов относительно исходной директории

### Созданы

- `.editorconfig`
- `.gitattributes`
- `.github/ISSUE_TEMPLATE/bug_report.yml`
- `.github/ISSUE_TEMPLATE/config.yml`
- `.github/ISSUE_TEMPLATE/feature_request.yml`
- `.github/pull_request_template.md`
- `.github/workflows/ci.yml`
- `.github/workflows/release.yml`
- `CHANGELOG.md`
- `CONTRIBUTING.md`
- `LICENSE`
- `README.ru.md`
- `SECURITY.md`
- `THIRD-PARTY-NOTICES.md`
- `assets/screenshots/appearance-dark.png`
- `global.json`
- `docs/release-preparation.md`

Также создана локальная служебная папка `.git/` и игнорируемые результаты проверок/сборки в `artifacts/`.

### Изменены

- `.gitignore`
- `README.md`
- `build.ps1`
- `docs/accent-fix.md`
- `docs/api-lifecycle-audit.md`
- `docs/architecture.md`
- `docs/autosave.md`
- `docs/configuration.md`
- `docs/interaction-fix.md`
- `docs/testing.md`
- `docs/ui-iteration-report.md`
- `docs/ui-refinement.md`
- `docs/ui-refresh.md`
- `docs/unified-appearance.md`
- `docs/volume-models.md`
- `src/App.xaml.cs`
- `src/VoicemeeterOSD.csproj`
- `tests/VoicemeeterOSD.Tests.csproj`
- `tools/IconBuilder/IconBuilder.csproj`

В исторических Markdown-отчётах добавлено только предупреждение об их статусе. В исходниках приложения изменены только версия в About и метаданные проекта; Remote/Core/OSD-логика и ресурсы интерфейса сохранены.

### Перемещены и удалены

Нет.
