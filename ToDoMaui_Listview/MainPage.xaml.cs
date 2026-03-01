using System.Collections.ObjectModel;

namespace ToDoMaui_Listview;

public partial class MainPage : ContentPage
{
    ObservableCollection<ToDoClass> todoList = new ObservableCollection<ToDoClass>();
    ToDoClass selectedItem;

    public MainPage()
    {
        InitializeComponent();
        todoLV.ItemsSource = todoList;
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            DisplayAlert("Error", "Title is required", "OK");
            return;
        }

        todoList.Add(new ToDoClass
        {
            id = todoList.Count + 1,
            title = titleEntry.Text,
            detail = detailsEditor.Text
        });

        ClearInputs();
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null) return;

        selectedItem = e.SelectedItem as ToDoClass;

        titleEntry.Text = selectedItem.title;
        detailsEditor.Text = selectedItem.detail;

        addBtn.IsVisible = false;
        editBtn.IsVisible = true;
        cancelBtn.IsVisible = true;
    }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedItem != null)
        {
            selectedItem.title = titleEntry.Text;
            selectedItem.detail = detailsEditor.Text;
        }

        ClearInputs();
        todoLV.SelectedItem = null;
    }

    private async void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is not Button btn || string.IsNullOrEmpty(btn.ClassId))
            return;

        if (!int.TryParse(btn.ClassId, out int id))
            return;

        var item = todoList.FirstOrDefault(x => x.id == id);
        if (item == null)
            return;

        bool confirm = await DisplayAlert("Delete Item", "Are you sure you want to delete this item?", "Yes", "No");
        if (!confirm) return;

        todoList.Remove(item);
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        ClearInputs();
        todoLV.SelectedItem = null;
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        todoLV.SelectedItem = null;
    }

    private void ClearInputs()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;

        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }
}