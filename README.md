# Interview Payload Parser

## Run the project

1. Open a terminal in the project directory.
2. Start the application:

```bash
dotnet restore
dotnet run
```

The app will be available at:

```text
http://localhost:5291
```

## Example requests

### CSV example

```bash
curl -i -X POST http://localhost:5291/api/v1/parse-content \
  -H "Content-Type: application/json" \
  -d '{
    "type": "CSV",
    "content": "aWQsbmFtZQoxLGFubmE="
  }'
```

### JSON example

```bash
curl -i -X POST http://localhost:5291/api/v1/parse-content \
  -H "Content-Type: application/json" \
  -d '{
    "type": "INTERNAL_JSON",
    "content": "eyJpZCI6MSwibmFtZSI6ImFubmEifQ=="
  }'
```
