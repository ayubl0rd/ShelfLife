# ShelfLife skeleton project

This copy of ShelfLife has a page for every task in the report's 1.2 milestones and Gantt chart.

## What works
- Landing page (`/`): hero, search bar, feature strip and category tiles
- Login, logout and registration (ASP.NET Core Identity, Admin and Customer roles)
- Navigation: header, footer and a menu that changes for admins
- Database tables, migrations and seed data (same as the full project)

## Skeleton pages (no real content yet)
Each one shows its Gantt chart task, its planned weeks and what it will do.

| Route | Page | Planned |
|---|---|---|
| /books | Browse books | Weeks 8 to 10 |
| /books/{id} | Book details | Weeks 8 to 10 |
| /cart | My bag | Weeks 8 to 11 |
| /checkout | Checkout | Weeks 8 to 11 |
| /orders | My orders | Weeks 9 to 11 |
| /orders/{id} | Order details | Weeks 9 to 11 |
| /profile | My profile | Weeks 5 to 6 |
| /about | Our story | Week 11 |
| /delivery | Delivery and conditions | Week 11 |
| /admin | Admin dashboard | Weeks 11 to 12 |
| /admin/orders | Orders | Weeks 9 to 11 |
| /admin/orders/{id} | Order details | Weeks 9 to 11 |
| /admin/inventory | Stock | Weeks 6 to 8 |
| /admin/books | Books | Weeks 5 to 8 |
| /admin/books/new, /admin/books/{id} | Add or edit book | Weeks 5 to 8 |
| /admin/categories | Categories | Weeks 5 to 8 |
| /admin/reviews | Reviews | Weeks 10 to 12 |
| /admin/users | Users | Weeks 5 to 6 |

## Planned REST APIs (Weeks 10 to 12)
These routes exist in `Endpoints/PlannedApiEndpoints.cs` and answer "501 Not Implemented" for now:
`GET /api/books/search`, `POST /api/listings/{id}/restock`, `POST /api/orders/checkout`,
`PATCH /api/orders/{id}/status`, `POST /api/books/{id}/reviews`.
