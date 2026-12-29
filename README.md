
<div align="center">
   <a href="#" rel="noopener">
      <img src="https://i.postimg.cc/nr4MrmkB/simple-art-readme-logo.png" alt="SimpleArt" />
   </a>
   <a href="https://shxnvrd.github.io/simple-art/" style="color:#ffffff" target="_blank">
      <h1>SimpleArt</h1>
   </a>
</div>

<p align="center">
   <a href="https://github.com/SHXNVRD/simple-art/actions/workflows/ci.yml"><img src="https://github.com/SHXNVRD/simple-art/actions/workflows/ci.yml/badge.svg" alt="CI"/></a>
   <a href="https://github.com/SHXNVRD/simple-art/actions/workflows/release.yml"><img src="https://github.com/SHXNVRD/simple-art/actions/workflows/realese.yml/badge.svg" alt="Release"/></a>
   <img src="https://img.shields.io/badge/Blazor-WebAssembly-512BD4" alt="Blazor WebAssembly"/>
   <img src="https://img.shields.io/badge/license-MIT-green.svg" alt="License MIT"/>
   <a href="https://shxnvrd.github.io/simple-art/"><img src="https://img.shields.io/badge/GitHub%20Pages-2ea44f" alt="Github Pages"/></a>
   <a href="https://hub.docker.com/r/shxnvrd/simple-art"><img src="https://img.shields.io/badge/Docker-Hub-blue" alt="Docker Hub"/></a>
</p>

## Вступление

SimpleArt — это клиентское open-source веб-приложение, содержащее различные гибко настраиваемые алгоритмы генерации растровых изображений.

## Возможности

### Конфиденциальность

- Приложение работает локально в вашем браузере.
- Ваши данные не собираются и никому не передаются.

### Функциональность

- Генерация изображений с заданными параметрами.
- Генерация случайного изображения.
- Скачивание сгенерированного изображения.
- Один и тот же сид приводит к генерации одинаковых изображений.

### Генераторы

- **Mandelbrot** — фрактальные изображения на основе множества Мандельброта.
- **Lunar Crater** — лунная поверхность с кратерами и направленным освещением.
- **Glyph** — сетка, заполненная глифами из предопределённых шрифтов.

## Установка

Вы можете самостоятельно развернуть SimpleArt у себя. Сделать это можно при помощи dotnet или docker, следуя инструкциям ниже:

### С помощью dotnet

Перед началом убедитесь, что у вас установлен [.NET 11.0](https://dotnet.microsoft.com/en-us/download/dotnet/11.0).

1. Установите `wasm-tools`:

   ```bash
   dotnet workload install wasm-tools
   ```

2. Для Linux дополнительно проверьте, установлен ли [python3](https://www.python.org/downloads/source/):

   ```bash
   python3 --version
   ```

3. Клонируйте GitHub-репозиторий:

   ```bash
   git clone https://github.com/shxnvrd/simple-art.git simple-art
   ```

4. Перейдите в директорию:

   ```bash
   cd simple-art
   ```

5. Восстановите зависимости:

   ```bash
   dotnet restore
   ```

6. Скомпилируйте проект:

   ```bash
   dotnet build simple-art.sln -c Release
   ```

7. Запустите проект:

   ```bash
   dotnet run --project src/Client/Client.csproj
   ```

Приложение запустится и будет доступно по адресу [http://localhost:5213](http://localhost:5213).

### С помощью Docker

Вы можете запустить приложение с помощью Docker разными способами.

#### Установка из Docker Hub

1. Загрузите образ из Docker Hub:

   ```bash
   docker pull shxnvrd/simple-art:latest
   ```

2. Запустите контейнер:

   ```bash
   docker run -d -p 5213:80 shxnvrd/simple-art:latest
   ```

#### Сборка docker-образа из исходников

1. Клонируйте GitHub-репозиторий:

   ```bash
   git clone https://github.com/shxnvrd/simple-art.git simple-art
   ```

2. Перейдите в директорию:

   ```bash
   cd simple-art
   ```

3. Соберите образ:

   ```bash
   docker build . -t shxnvrd/simple-art --file ./src/Client/Dockerfile
   ```

4. Запустите контейнер:

   ```bash
   docker run -d -p 5213:80 shxnvrd/simple-art
   ```

#### С помощью docker compose

1. Клонируйте GitHub-репозиторий:

   ```bash
   git clone https://github.com/shxnvrd/simple-art.git simple-art
   ```

2. Перейдите в директорию:

   ```bash
   cd simple-art
   ```

3. Соберите образ:

   ```bash
   docker compose build
   ```

4. Запустите контейнер:

   ```bash
   docker compose up
   ```

Приложение запустится и будет доступно по адресу [http://localhost:5213](http://localhost:5213).

## Ссылки
- [Docker Hub](https://hub.docker.com/r/shxnvrd/simple-art)
- [Веб-версия на GitHub Pages](https://shxnvrd.github.io/simple-art/)
