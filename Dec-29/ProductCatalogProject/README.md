# Product Catalog – ASP.NET Core Web API + Angular

This project follows the uploaded **Product API and Angular Integration** exercise:
- ASP.NET Core Web API named `ProductAPI`
- EF Core + SQL Server database `ProductCatalogDB`
- CRUD endpoints at `/api/products`
- CORS for `http://localhost:4200`
- Angular product list, details, add/edit form, and delete
- Product thumbnails stored as URL strings

## Requirements
- .NET 10 SDK (or change the target framework in `ProductAPI.csproj` to your installed SDK)
- SQL Server / SQL Server LocalDB
- Node.js 20.19+ or 22.12+
- Angular CLI 21

## 1. Configure SQL Server
The default connection string uses LocalDB:
`(localdb)\\MSSQLLocalDB`

If you use SQL Server Express or another SQL Server instance, update `ConnectionStrings:DefaultConnection` in:
`backend/ProductAPI/appsettings.json`

## 2. Run the API and create the database
Open a terminal in `backend/ProductAPI`:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

The API prints its actual localhost URL. The default launch profile uses `http://localhost:5288`.
Open `http://localhost:5288/swagger` to test, if Swagger is enabled in Development.

The first run seeds 8 sample products across 3 categories. Thumbnail URLs are remote image URLs.

## 3. Run Angular
Open another terminal:

```powershell
cd frontend
npm install
npm start
```

Open `http://localhost:4200`.

Angular calls `http://localhost:5288/api/products`. If your API uses another port, update
`apiUrl` in `frontend/src/app/services/product.service.ts`.

## 4. Postman endpoints
| Method | URL | Purpose |
|---|---|---|
| GET | `http://localhost:5288/api/products` | All products |
| GET | `http://localhost:5288/api/products/1` | One product |
| POST | `http://localhost:5288/api/products` | Create |
| PUT | `http://localhost:5288/api/products/1` | Update |
| DELETE | `http://localhost:5288/api/products/1` | Delete |

Example POST body (do not include `id`):
```json
{
  "title": "Cricket Helmet",
  "description": "Protective cricket helmet",
  "category": "sports-accessories",
  "price": 44.99,
  "stock": 12,
  "thumbnail": "https://cdn.dummyjson.com/product-images/1/thumbnail.jpg"
}
```

## Notes
- API model validation checks required text, positive price, non-negative stock, and an absolute HTTP(S) thumbnail URL.
- The API returns 404 for missing product IDs.
- `EnsureCreated` is intentionally not used. Create/update the database with EF Core migrations as shown above.
