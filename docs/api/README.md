# API documentation (Postman)

| File | What it is |
|---|---|
| `Laqeetha.postman_collection.json` | The collection (format v2.1): every endpoint EP-01 to EP-26 in folders by area, with example responses, and a **Walkthrough** folder that runs the main scenario for both roles. |
| `Laqeetha.postman_environment.json` | The two values you may change: `baseUrl` and `employeeNumber`. |

There are no real passwords and no live addresses in these files. The walkthrough creates its own random password on each run.

## How the API is protected

- **Cookie, not Bearer.** `POST /api/auth/login` sets the cookie `Laqeetha.Auth`, and Postman sends it back by itself.
- **The cookie is Secure**, so use an **https** address. With an `http://` address the login answers 200, but the next request gets 401, because the cookie is not sent back. Some tools make an exception for `http://localhost`; do not depend on it.
- **Anti-forgery token.** Every POST, PUT and DELETE needs the header `RequestVerificationToken`. The pre-request script of the collection opens the home page, reads the token from the `<meta>` tag and puts it in the variable `antiforgeryToken`. The token belongs to the current user and changes after login and logout, so the script reads a new one before each of these requests.

## 1. Start the application over https on your PC

You need Docker, the .NET 10 SDK and the `.env` file (see the main `README.md`). Run these lines in PowerShell, one by one, in the repository folder.

Export your ASP.NET Core development certificate with a random password:

```powershell
New-Item -ItemType Directory -Force "$HOME\.aspnet\https"
$CERT = [guid]::NewGuid().ToString("N")
dotnet dev-certs https -ep "$HOME\.aspnet\https\laqeetha.pfx" -p $CERT
```

Build the image and start SQL Server and the application on https://localhost:8443:

```powershell
docker compose build web
docker compose run -d --rm --name laqeetha-https -p 8443:8443 -v "$HOME\.aspnet\https:/https:ro" -e "ASPNETCORE_URLS=https://+:8443" -e "ASPNETCORE_Kestrel__Certificates__Default__Path=/https/laqeetha.pfx" -e "ASPNETCORE_Kestrel__Certificates__Default__Password=$CERT" web
```

When you finish, stop the application and SQL Server (the data stays in the volume):

```powershell
docker stop laqeetha-https
docker compose down
```

## 2. Import the files into Postman

1. Use the Postman **desktop** application. (The web version cannot reach `localhost` without the desktop agent.)
2. **Import** → choose both JSON files in `docs/api`.
3. Select the environment **Laqeetha (local)** at the top right.
4. The development certificate is not signed by a public authority. For `localhost` only: **Settings → General → SSL certificate verification → Off**. Turn it on again for a real server.

## 3. Set the variables

| Variable | Meaning |
|---|---|
| `baseUrl` | The address of the application, with `https://` and without `/` at the end. Default: `https://localhost:8443`. |
| `employeeNumber` | An authorized Employee Number that is not registered yet. |

**Each Employee Number works only once.** The database starts with `EMP1001`, `EMP1002`, `EMP1003` and `EMP1004`. After a run, change `employeeNumber` to the next one. If a number is already used, the request "Register the Security Officer" returns 400 `REGISTRATION_REJECTED`.

The other variables (emails, Student ID, password, record IDs, dates) are filled by the scripts.

## 4. Run the walkthrough

Right-click the folder **Walkthrough** → **Run folder** → keep the order → **Run**.
The requests depend on each other, so always run the whole folder from the first request.

The same run from the command line (needs Node.js):

```powershell
npx newman run docs/api/Laqeetha.postman_collection.json -e docs/api/Laqeetha.postman_environment.json --folder Walkthrough --insecure
```

To use another Employee Number, add `--env-var "employeeNumber=EMP1002"`.
`--insecure` accepts the development certificate. Use it for `localhost` only.

The endpoint folders are the reference. After a walkthrough you can also send their requests one by one: log in first with EP-03, and the variables already hold real IDs.

## 5. Publish the documentation

1. In Postman, open the collection → **View complete documentation** → **Publish**.
2. Choose the environment **Laqeetha (local)** or a new one with the public address.
3. Check the preview: no password, no personal email and no private address may appear.
4. **Publish**, then copy the public link.

After a change in the collection: **Export** it (Collection v2.1) over the file in `docs/api` and open a Pull Request.
Before the export, clear the values of the collection variables, so no value from your own runs enters the repository.
