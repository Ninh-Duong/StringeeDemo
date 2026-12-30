# StringeeDemo

An ASP.NET Core 8 demo of the [Stringee](https://stringee.com) Call API: app-to-phone and phone-to-app calls, call recording download, call log, and a live webhook viewer over SignalR.

## Configure

Create an API key in the Stringee dashboard and store it with .NET user secrets. Never put real values in `appsettings.json`.

```bash
dotnet user-secrets set "Stringee:ApiKeySid" "<your key SID>"
dotnet user-secrets set "Stringee:ApiKeySecret" "<your key secret>"
dotnet user-secrets set "Stringee:Phone" "<your Stringee number>"
```

In a container, use the environment variables `Stringee__ApiKeySid`, `Stringee__ApiKeySecret` and `Stringee__Phone`.

## Run

```bash
dotnet run --launch-profile http
```

Open http://localhost:5140.

To receive Stringee webhooks on your machine, forward a [smee.io](https://smee.io) channel:

```bash
npx smee-client --url https://smee.io/<your-channel> --target http://localhost:5140/api/webhook
```

## Demo only

The API has no user login: anyone who can reach the server can request a call token. Run it on your own machine and do not expose it to the internet.

## License

[MIT](LICENSE). The Stringee SDK (`wwwroot/js/latest.sdk.bundle.min.js`) and the libraries in `wwwroot/lib` keep their own licenses.
