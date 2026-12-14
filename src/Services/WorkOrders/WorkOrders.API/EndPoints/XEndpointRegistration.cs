namespace WorkOrders.API.EndPoints;

public static class EndpointRegistration
{
    public static IEndpointRouteBuilder MapAllEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        #region CarPart Endpoints
        CreateCarPartEndpoint.Map(api);
        UpdateUnitPriceEndpoint.Map(api);
        DeactivateCarPartEndpoint.Map(api);
        ActivateCarPartEndpoint.Map(api);
        AdjustCarPartStockEndpoint.Map(api);
        UpdateCarPartEndpoint.Map(api);
        #endregion

        #region WorkOrder Endpoints
        
        CreateWorkOrderEndpoint.Map(app);
        UpdateWorkOrderEndpoint.Map(app);
        AssignMechanicEndpoint.Map(app);
        AssignStatusWorkOrderEndpoint.Map(app);
        CompleteWorkOrderEndpoint.Map(app);
        AddPartToWorkOrderEndpoint.Map(app);
        AddLaborToWorkOrderEndpoint.Map(app);
        RemoveWorkOrderLineEndpoint.Map(app);
        
        #endregion
        
        return app;
    }
}