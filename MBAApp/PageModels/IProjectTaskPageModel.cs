using CommunityToolkit.Mvvm.Input;
using MBAApp.Models;

namespace MBAApp.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}