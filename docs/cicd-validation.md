> Historical initial validation of the two-job release pipeline. Its first tagged run
> later built successfully but failed to transfer files because Actions Artifact Storage
> quota was exhausted. The current pipeline publishes directly from one runner; see
> [builds and delivery](build-and-release.md#delivery). This report retains the original
> local test evidence and permission design for that earlier implementation.

# CI/CD, Installer и Windows 10/11 — результаты проверки

Все изменения локальные. Коммиты, теги, push, реальные Releases и изменения
настроек GitHub не выполнялись. Пользовательская установка приложения, Runtime,
настройки Windows и Voicemeeter не изменялись. Действующий OSD оставлен работающим.

## Итоговая схема

CI на push/PR в main и ручном запуске вызывает общий `build.ps1`: restore → Release
x64 → 40 существующих тестов → две публикации → Inno Setup → Portable ZIP → SHA-256
→ контроль метаданных/состава. CI не публикует пользовательские артефакты.

CD на тег `v*` сначала строго проверяет SemVer, затем выполняет тот же build.
Read-only build job передаёт ровно три файла отдельному publish job. Только publish
имеет contents:write; используется GITHUB_TOKEN, без PAT. Контрольные суммы повторно
проверяются. Публикация одного тега сериализована. Существующий Release вызывает
конфликт без перезаписи; prerelease не становится стабильным Latest. Стабильный
релиз публикуется без Draft, с автоматически созданными notes и пояснением вариантов.
Удалённый workflow ещё не запускался — для этого требуется push пользователя.

## Версионирование

Тег — единственный источник публичной версии. `v1.2.3-beta.1` даёт Version и
InformationalVersion `1.2.3-beta.1`, AssemblyVersion/FileVersion `1.2.3.0`.
В Inno числовые поля также четырёхкомпонентные, текстовые сохраняют SemVer.
About читает метаданные сборки через BuildInformation, без константы версии.
Git hash не добавляется, исходники в процессе CI не переписываются.
Без явной версии используется `0.0.0-dev`; первый планируемый релиз остаётся 0.1.0.

Парсер принимает стабильные, prerelease и build metadata, отклоняет ведущие нули
числовых идентификаторов, пустые части, лишние символы, неправильный префикс и
переводы строки. Ограничение числовых компонентов 65534 связано с CLR/Windows,
а не с грамматикой SemVer; слишком большие корректные числа не упаковываются.

## Runtime и установщик

Inno Setup 6.7.4 подготовлен в официальном portable-режиме в игнорируемой папке
проекта, без системной установки компилятора. Его загрузка закреплена SHA-256
из официального immutable release и проверена Authenticode.

Setup — framework-dependent, без Runtime и portable.flag. При наличии фактического
64-битного хоста и файлов Microsoft.WindowsDesktop.App + Microsoft.NETCore.App
стабильной линии 10.0.x с нужным patch зависимость не скачивается. Учитываются
DOTNET_ROOT_X64/DOTNET_ROOT, зарегистрированный x64 InstallLocation и стандартная
папка, согласно приоритету apphost. Простого названия SDK, base/ASP.NET Runtime
или x86 Desktop Runtime недостаточно. Политика приложения явно LatestPatch.

Для сборки получены Microsoft release metadata и Desktop Runtime 10.0.16 x64.
Проверены официальный SHA-512 и действительная подпись Microsoft. SHA-256 ровно
этого файла закреплён в установщике вместе с HTTPS URL. На компьютере пользователя
Inno проверяет SHA-256 до запуска: это те же байты, подлинность которых проверена
при сборке. TLS/подписи не отключены. Обработка ошибок загрузки, отмены, отказа UAC,
ошибок Runtime и кодов перезагрузки реализована, но не проверена установкой на VM.
После запуска Runtime наличие зависимости проверяется повторно до замены файлов.

При отсутствии зависимости интерактивный Setup просит согласие; silent-режим
требует явного /INSTALLRUNTIME=1 или заранее установленного Desktop Runtime.
Повышение прав относится только к отдельному установщику Microsoft. При запросе
перезагрузки отключается постустановочный запуск. Voicemeeter не устанавливается.

Приложение устанавливается для текущего пользователя, с постоянным AppId,
русским/английским языком, ярлыком меню Пуск, необязательным ярлыком рабочего стола
и необязательным запуском. Обновление сохраняет настройки. AppMutex требует
штатного выхода через трей перед обновлением/удалением; принудительного завершения
нет. Деинсталлятор сохраняет конфигурацию и сторонние компоненты, а автозапуск
удаляет только при точном соответствии пути удаляемому EXE.

## Совместимость Windows

Целевые системы: **Windows 10 22H2 x64, build 19045, и Windows 11 x64**.
Проверены все нативные импорты; Windows 11-only API не обнаружены. PerMonitorV2,
User32 и системная тема доступны на целевой Windows 10. Дополнительный fallback
оформления не нужен; визуальный стиль и логика Remote API не менялись.

TFM/SupportedOSPlatformVersion используют реальную Windows 10 SDK-базу 19041.0;
продуктовый минимум 19045 проверяется при запуске и в Inno MinVersion=10.0.19045.
WinRT-проекции не используются и не добавляются к зависимостям. Manifest содержит
Windows 10/11 supportedOS GUID, amd64, asInvoker, PerMonitorV2 и longPathAware.
Проверка списка пакетов подтвердила отсутствие новых NuGet runtime-зависимостей.

Совместимость приложения не означает наличие поддержки или обновлений безопасности
самой ОС со стороны Microsoft. Подробности и источники — [windows-compatibility.md](windows-compatibility.md).

## Выполнено локально

- Windows 11 x64, build 22621; .NET SDK 10.0.405; Inno Setup 6.7.4.
- Полная стабильная сборка 0.1.0: restore, Release x64 без предупреждений/ошибок,
  **40/40 тестов**, две публикации и успешная компиляция Inno.
- Полная prerelease-сборка 1.2.3-beta.1: те же этапы, **40/40 тестов**, успешная
  компиляция Inno и корректное сохранение суффикса в текстовых полях.
- Дополнительная сборка без Version: успешна; About и метаданные дают 0.0.0-dev.
- В реальных собранных assembly проверены BuildInformation.Version/AboutText
  для 0.1.0, 1.2.3-beta.1 и 0.0.0-dev. Это проверка фактического текста, используемого
  окном About; ручное открытие этого окна отдельно не выполнялось.
- Проверены PE-версии EXE и установщика, четыре числовых компонента и полная SemVer.
- Новый стабильный Portable запущен с --smoke на Windows 11: создание окна,
  объединение событий, NOACTIVATE/TOOLWINDOW/TRANSPARENT и expiry — PASS, exit=0.
- ZIP: portable.flag и ресурсы присутствуют; Runtime license notices сохранены;
  VB-Audio DLL/установщиков, PDB, пользовательских настроек и логов нет.
- Контрольные суммы совпадают; SHA256SUMS содержит ровно два файла.
- YAML, встроенные PowerShell-блоки workflows, скрипты, валидные/невалидные теги и
  локальные ссылки документации проверены. Галерея и исходные PNG сохранены.
- Прямые изменения исходников приложения ограничены About, проверкой минимальной
  ОС, метаданными проекта и manifest; Core/Remote/OSD/визуальные ресурсы не менялись.
- LICENSE и THIRD-PARTY-NOTICES.md сохранены без изменения байтов.

## Полученные артефакты

Тестовая prerelease-версия используется только как проверка конвейера и не является
объявленным или опубликованным релизом. Размеры указаны в байтах.

| Файл | Байт | Локальная папка |
| --- | ---: | --- |
| `SHA256SUMS.txt` | 215 | `artifacts/cicd-stable-final/release/` |
| `VoicemeeterOSD-0.1.0-win-x64-portable.zip` | 76202070 | `artifacts/cicd-stable-final/release/` |
| `VoicemeeterOSD-0.1.0-win-x64-setup.exe` | 2201150 | `artifacts/cicd-stable-final/release/` |
| `SHA256SUMS.txt` | 229 | `artifacts/cicd-prerelease-final/release/` |
| `VoicemeeterOSD-1.2.3-beta.1-win-x64-portable.zip` | 76202116 | `artifacts/cicd-prerelease-final/release/` |
| `VoicemeeterOSD-1.2.3-beta.1-win-x64-setup.exe` | 2201201 | `artifacts/cicd-prerelease-final/release/` |

Папки work, временные сборки и загруженные инструменты — только игнорируемые
локальные материалы. Публиковать нужно три файла из release, а не весь OutputRoot.

## Не проверено и почему

- **Windows 10 недоступна**: запуск приложения и Setup на Windows 10 не проверен.
- Полная установка Setup не выполнялась даже на Windows 11: нет подготовленной
  изолированной VM, а основную систему и её пользовательскую установку менять нельзя.
- Остаются clean install с/без Desktop Runtime, x86/base-only отрицательные случаи,
  offline/cancel/hash failure/UAC refusal, ошибки и reboot Runtime, silent install,
  обновление, сохранность настроек, деинсталляция и условное удаление автозапуска.
- Установщик скомпилирован и его метаданные проверены; это **не** утверждение, что
  пользовательская установка/удаление успешно прошли.
- Настоящий перезапуск Voicemeeter не выполнялся. Существующие fake-проверки сессии
  проходят; новая логика установки не останавливает микшер.
- Реальные CI/CD и GitHub Release ещё не запускались. Репутация/подпись собственных
  EXE и Setup не добавлена; они остаются неподписанными.
- Запуск OSD пользователем в самый последний момент замены файлов не является
  полностью атомарным сценарием; не запускайте приложение во время установки.
- Зафиксированный Runtime URL может стать недоступным в будущем: ручная установка
  совместимого Desktop Runtime остаётся документированным выходом, без обхода хеша.

## Принятые решения

Общий build.ps1 вместо отдельного CI-конвейера; раздельные build/publish jobs ради
минимальных прав; официальный portable compiler; фиксированный verified download
вместо Runtime внутри Setup; явное согласие на зависимость в silent-режиме;
блокировка работающего OSD по mutex вместо принудительного закрытия; SDK-база
Windows 10 и отдельная точная проверка 22H2. Исторические отчёты сохранены, новая
галерея не перезаписана. Лицензии и оформление приложения не менялись.

## Команды

```powershell
./build.ps1 -Version 0.1.0 -Configuration Release -OutputRoot ./artifacts/local-0.1.0
./build.ps1 -Version 1.2.3-beta.1 -OutputRoot ./artifacts/local-beta
```

После проверки VM и ручного просмотра изменений — команды владельца, **не выполненные агентом**:

```powershell
git add --all
git diff --cached --check
git diff --cached
git commit -m "Prepare VoicemeeterOSD CI/CD and installer"
git push -u origin main
# Дождитесь успешного CI перед отправкой тега:
git tag -a v0.1.0 -m "VoicemeeterOSD 0.1.0"
git push origin v0.1.0
```

Отправка тега автоматически создаст реальный Release. Подробности:
[build-and-release.md](build-and-release.md), [installer/README.md](../installer/README.md).

## Файлы

### Изменены

- `.github/workflows/ci.yml`
- `.github/workflows/release.yml`
- `CONTRIBUTING.md`
- `README.md`
- `README.ru.md`
- `build.ps1`
- `docs/README.md`
- `docs/architecture.md`
- `docs/installation.md`
- `docs/release-preparation.md`
- `docs/testing.md`
- `docs/troubleshooting.md`
- `src/App.xaml.cs`
- `src/VoicemeeterOSD.csproj`
- `src/app.manifest`
- `tests/VoicemeeterOSD.Tests.csproj`
- `tools/IconBuilder/IconBuilder.csproj`

### Созданы

- `Directory.Build.props`
- `docs/build-and-release.md`
- `docs/windows-compatibility.md`
- `installer/README.md`
- `installer/VoicemeeterOSD.iss`
- `src/BuildInformation.cs`
- `tools/Get-DesktopRuntime.ps1`
- `tools/Get-InnoSetup.ps1`
- `tools/ReleaseVersion.ps1`
- `docs/cicd-validation.md`

Удалений нет. Локальные результаты и средства проверки находятся в игнорируемом `artifacts/`.
