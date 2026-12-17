# CourseMaster

## FAQ

1. **What are the prerequisites for running CourseMaster?**

   1) A `.env` file is required to store environment variables used by the application. It must have the following structure:

   ```
      # PostgreSQL
      POSTGRES_USER=
      POSTGRES_PASSWORD=
      POSTGRES_DB=
      
      # pgAdmin
      PGADMIN_DEFAULT_EMAIL=
      PGADMIN_DEFAULT_PASSWORD=
      
      # JWT
      JWT_SYMMETRIC_SECRET_KEY=
   ```

   2) Docker must be installed on your device.

2. **What initial settings are required for local development?**

   1) The .NET 11.0 SDK must be installed on your device.

   2) User Secrets must be added to CourseMaster and CourseMaster.Infrastructure.Database projects. The secrets must have this scrtucture:

      ```json
      {
        "ConnectionStrings": {
          "DefaultConnection": "Host=localhost;Port=5433;Database=;Username=admin;Password="
        },
      
        "JwtSymmetric": {
          "SecretKey": 
        }
      }
      ```

3. **How to config pgAdmin?**

   Follow these steps:

   1) Open http://localhost:5050/ in your browser.

   2) Log in using your pgAdmin credentials.

   3) Add a new server and set its host address to `host.docker.internal`.
