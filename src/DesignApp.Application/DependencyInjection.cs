using DesignApp.Application.Helpers;
using DesignApp.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace DesignApp.Application;

/// <summary>Registers the Application layer's services.</summary>
public static class DependencyInjection
{
    /// <summary>Adds the use cases (such as <see cref="UploadRoom"/>) and the system clock.</summary>
    /// <param name="services">The service collection to add to.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<UploadRoom>();
        services.AddScoped<GetRoom>();
        services.AddScoped<CreatePlan>();
        services.AddScoped<BuildPlanFromRoom>();
        services.AddScoped<BuildPlanFromLibrary>();
        services.AddScoped<VoteGalleryItem>();
        services.AddScoped<ListBlogReads>();
        services.AddScoped<SetBlogRead>();
        services.AddScoped<ListBlogVotes>();
        services.AddScoped<VoteBlogPost>();
        services.AddScoped<DeleteRoomTake>();
        services.AddScoped<GetPlan>();
        services.AddScoped<SavePlan>();
        services.AddScoped<GetPlans>();
        services.AddScoped<GetPlanRooms>();
        services.AddScoped<DeletePlan>();
        services.AddScoped<UploadProduct>();
        services.AddScoped<GetProducts>();
        services.AddScoped<DeleteProduct>();
        services.AddScoped<UpdateProduct>();
        services.AddScoped<SuggestProductDetails>();
        services.AddScoped<DescribePlanObject>();
        services.AddScoped<GeneratePlanRoom>();
        services.AddScoped<GeneratePlanPanorama>();
        services.AddScoped<SaveRoomPanoramaView>();
        services.AddScoped<PlanPhotos>();
        services.AddScoped<UploadedPhotoReferences>();
        services.AddScoped<GetRoomTakes>();
        services.AddScoped<ChangeRoomTake>();
        services.AddScoped<RedesignRoom>();
        services.AddScoped<ChooseRoomTake>();
        services.AddScoped<DescribeRoomTake>();
        services.AddScoped<SaveRoomToPlanDesign>();
        services.AddScoped<TakeStore>();
        services.AddScoped<PlanDesigns>();
        services.AddScoped<FloorRooms>();
        services.AddScoped<SaveGuestRooms>();
        services.AddScoped<GetFloors>();
        services.AddScoped<CreateFloor>();
        services.AddScoped<SaveFloor>();
        services.AddScoped<AddRoomToFloor>();
        services.AddScoped<DeleteFloor>();
        services.AddScoped<CreateDesign>();
        services.AddScoped<EditDesignDetails>();
        services.AddScoped<SetDesignPublic>();
        services.AddScoped<SetRoomPublic>();
        services.AddScoped<BrowseGallery>();
        services.AddScoped<GetGalleryItem>();
        services.AddScoped<AddRoomToDesign>();
        services.AddScoped<RemoveRoomFromDesign>();
        services.AddScoped<GetDesigns>();
        services.AddScoped<DeleteDesign>();
        services.AddScoped<RoomRemover>();
        services.AddScoped<DeleteUnsavedRooms>();
        services.AddScoped<DeleteUnfinishedPlans>();

        return services;
    }
}
