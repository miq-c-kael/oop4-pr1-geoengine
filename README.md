# ПР 1 — GeoEngine

Библиотека геометрических операций на C# (.NET 8) с модульными тестами NUnit.

## Что внутри

| Папка | Содержимое |
|---|---|
| `GeoEngine/` | Class Library. Публичные методы: `DotProduct`, `CrossProduct`, `IsPointInsideConvexPolyhedron`, `DistanceBetweenSegments`, `MomentOfInertia`. Типы: `Point`, `Vector`, `Segment`, `Face`, `Axis`, `MassPoint`. |
| `GeoEngine.Tests/` | 27 NUnit-тестов по 4 фикстурам. |

## Сборка и запуск тестов

```pwsh
dotnet build
dotnet test
```

Требуется **.NET 8 SDK**.
