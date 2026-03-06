# Реализация задания по ASP.NET Core Identity

## ✅ Все требования выполнены:

### 1. ✅ Регистрация пользователя
- **Контроллер**: `AccountController.Register()`
- **View**: `Views/Account/Register.cshtml`
- **ViewModel**: `RegisterViewModel`
- После регистрации выполняется автоматический вход и редирект на страницу заметок

### 2. ✅ Авторизация пользователя
- **Контроллер**: `AccountController.Login()`
- **View**: `Views/Account/Login.cshtml`
- **ViewModel**: `LoginViewModel`
- После входа выполняется редирект на страницу с персональными заметками (`Notes/Index`)

### 3. ✅ Редактирование личных данных
- **Контроллер**: `ProfileController.Edit()`
- **View**: `Views/Profile/Edit.cshtml`
- **ViewModel**: `EditProfileViewModel`
- Пользователь может редактировать свой Email и Year (год рождения)
- Доступ к функционалу через меню "Профиль" → "Редактировать профиль"

### 4. ✅ Смена пароля
- **Контроллер**: `ProfileController.ChangePassword()`
- **View**: `Views/Profile/ChangePassword.cshtml`
- **ViewModel**: `ChangeMyPasswordViewModel`
- Требуется текущий пароль для смены на новый
- Валидация совпадения нового пароля с подтверждением
- Доступ через меню "Профиль" → "Сменить пароль"

### 5. ✅ Хранение и управление личными заметками
#### Модель данных:
- **Entity**: `Note` (Id, Name, Description, UserId, User)
- **Repository**: `INoteRepository` / `NoteRepository`
- Связь заметки с пользователем через `UserId`

#### CRUD операции:
- **Create** - `NotesController.Create()` + `Views/Notes/Create.cshtml`
- **Read** - `NotesController.Index()` (список) + `NotesController.Details()` (детали)
  - `Views/Notes/Index.cshtml`
  - `Views/Notes/Details.cshtml`
- **Update** - `NotesController.Edit()` + `Views/Notes/Edit.cshtml`
- **Delete** - `NotesController.Delete()` + `Views/Notes/Delete.cshtml`

#### Авторизация:
- Политика `CanManageNote` с `IsNoteOwnerHandler`
- Проверка владельца заметки перед изменением/удалением

## Навигация
- **Меню**: Добавлена ссылка "Профиль" в навигационное меню
- **Редирект после входа**: Автоматический переход на `Notes/Index`
- **Защита**: Все действия с заметками и профилем требуют аутентификации (`[Authorize]`)

## Дополнительно реализовано:
- Административные функции в `UsersController` (управление пользователями)
- Управление ролями в `RolesController`
- Инициализация данных через `RoleInitializer` и `NotesInitializer`
