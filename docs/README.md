# Documentation / Документация

[English overview](../README.md) · [Обзор на русском](../README.ru.md)

Start with installation and configuration. Engineering reports are kept separately
from the user guides; their historical results do not describe new release testing.

Начните с установки и настройки. Инженерные отчёты сохранены отдельно от руководств;
их исторические результаты не являются новой проверкой релиза.

| English | Русский | Guide / Документ |
| --- | --- | --- |
| Install, choose a build, verify SHA-256, update | Установка, выбор сборки, SHA-256, обновление | [Installation](installation.md) |
| Rules, appearance, monitors, settings storage | Правила, оформление, мониторы, хранение настроек | [Configuration](configuration.md) |
| Connection problems, diagnostics, limitations | Проблемы подключения, диагностика, ограничения | [Troubleshooting](troubleshooting.md) |
| Gain in dB, percent and balanced percent | Gain в dB, процентах и сбалансированной модели | [Gain models](volume-models.md) |
| Build and run existing checks | Сборка и существующие проверки | [Testing](testing.md) |
| Installer, versioning and CI/CD | Установщик, версионирование и CI/CD | [Builds and delivery](build-and-release.md) |
| Windows 10/11 compatibility | Совместимость с Windows 10/11 | [Windows compatibility](windows-compatibility.md) |
| Current validation and remaining scenarios | Текущие проверки и непроверенные сценарии | [CI/CD validation](cicd-validation.md) |
| Application structure and resource lifetime | Устройство приложения и управление ресурсами | [Architecture](architecture.md) |
| Remote API Login/Logout ownership | Управление сессией Login/Logout | [Remote API lifecycle audit](api-lifecycle-audit.md) |

## Development / Разработка

[Contributing](../CONTRIBUTING.md) · [Security](../SECURITY.md) ·
[Changelog](../CHANGELOG.md) · [Project license](../LICENSE) ·
[Third-party notices](../THIRD-PARTY-NOTICES.md)

## Engineering history / История разработки

These reports retain the reasoning and earlier observations behind the implementation.
See [release preparation](release-preparation.md) for the previous release audit,
including its testing limits and local publication commands. It records that audit,
not the latest screenshot inventory or a published release.

Эти документы сохраняют причины решений и прежние наблюдения. [Подготовка релиза](release-preparation.md)
описывает предыдущий аудит, его ограничения и команды публикации; это не актуальная
опись скриншотов и не свидетельство опубликованного релиза.

- [Autosave](autosave.md)
- [Unified appearance](unified-appearance.md)
- [Accent colors](accent-fix.md)
- [UI refresh](ui-refresh.md)
- [UI refinement](ui-refinement.md)
- [Rule selection and UI iteration](ui-iteration-report.md)
- [Interaction fixes](interaction-fix.md)
