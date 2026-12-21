namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

public interface IWorkspaceSectionFactory
{
    ContentView GetOrCreate(bool isOwner, string sectionKey);
}