using MHWApp.Api.Data;
using MHWApp.Library.Model.Interface;
using Microsoft.EntityFrameworkCore;

namespace MHWApp.Api.Endpoint
{

    public static class GenericEndpoints
    {
        public static RouteHandlerBuilder MapGetGenericList<T>(
            this IEndpointRouteBuilder app,
            string endpoint,
            Func<AppDbContext, IQueryable<T>> query,
            params string[] requiredRoles)
        {
            var builder = app.MapGet(endpoint, async (
                AppDbContext dbContext) =>
            {
                var entities = await query(dbContext).ToListAsync();

                return Results.Ok(entities);
            });

            return ApplyAuthorization(builder, requiredRoles);
        }

        public static RouteHandlerBuilder MapGetGenericById<T>(
            this IEndpointRouteBuilder app,
            string endpoint,
            Func<AppDbContext, IQueryable<T>> query,
            params string[] requiredRoles)
        {
            var builder = app.MapGet(endpoint, async (
                int id,
                AppDbContext dbContext) =>
            {
                var entity = await query(dbContext)
                    .FirstOrDefaultAsync(e =>
                        EF.Property<int>(e!, "Id") == id);

                if (entity is null)
                    return Results.NotFound();

                return Results.Ok(entity);
            });

            return ApplyAuthorization(builder, requiredRoles);
        }

        public static RouteHandlerBuilder MapPostGeneric<T>(
            this IEndpointRouteBuilder app,
            string endpoint,
            Func<AppDbContext, IQueryable<T>> query,
            params string[] requiredRoles)
            where T : class, IName
        {
            var builder = app.MapPost(endpoint, async (
                T newEntity,
                AppDbContext dbContext) =>
            {
                var nameExists = await query(dbContext)
                    .AnyAsync(e => e.Name == newEntity.Name);

                if (nameExists)
                    return Results.Conflict();

                await dbContext.Set<T>().AddAsync(newEntity);
                await dbContext.SaveChangesAsync();

                return Results.Created(endpoint, newEntity);
            });

            return ApplyAuthorization(builder, requiredRoles);
        }

        public static RouteHandlerBuilder MapPutGeneric<T>(
            this IEndpointRouteBuilder app,
            string endpoint,
            Func<AppDbContext, IQueryable<T>> query,
            params string[] requiredRoles)
            where T : class
        {
            var builder = app.MapPut(endpoint, async (
                int id,
                T updatedEntity,
                AppDbContext dbContext) =>
            {
                var entity = await query(dbContext)
                    .FirstOrDefaultAsync(e =>
                        EF.Property<int>(e!, "Id") == id);

                if (entity is null)
                    return Results.NotFound();

                dbContext.Entry(entity).CurrentValues.SetValues(updatedEntity);

                await dbContext.SaveChangesAsync();

                return Results.NoContent();
            });

            return ApplyAuthorization(builder, requiredRoles);
        }

        public static RouteHandlerBuilder MapDeleteGeneric<T>(
            this IEndpointRouteBuilder app,
            string endpoint,
            Func<AppDbContext, IQueryable<T>> query,
            params string[] requiredRoles)
            where T : class
        {
            var builder = app.MapDelete(endpoint, async (
                int id,
                AppDbContext dbContext) =>
            {
                var entity = await query(dbContext)
                    .FirstOrDefaultAsync(e =>
                        EF.Property<int>(e, "Id") == id);

                if (entity is null)
                    return Results.NotFound();

                dbContext.Set<T>().Remove(entity);
                await dbContext.SaveChangesAsync();

                return Results.NoContent();
            });

            return ApplyAuthorization(builder, requiredRoles);
        }

        private static RouteHandlerBuilder ApplyAuthorization(
            RouteHandlerBuilder builder,
            string[] requiredRoles)
        {
            var roles = requiredRoles.Length > 0
                ? requiredRoles
                : ["Master"];

            return builder.RequireAuthorization(policy =>
                policy.RequireRole(roles));
        }
    }
}
