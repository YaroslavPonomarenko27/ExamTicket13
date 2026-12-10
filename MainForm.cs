namespace ExamTicket13;

public sealed class MainForm : Form
{
    private readonly (string Name, string Status)[] _clients =
    {
        ("Олена", "Активний"),
        ("Ігор", "Неактивний"),
        ("Марія", "Активний")
    };

    private readonly ComboBox _statusCombo = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 180
    };
    private readonly Label _countLabel = new() { AutoSize = true };
    private readonly ListBox _clientsList = new() { Dock = DockStyle.Fill };

    public MainForm()
    {
        Text = "Клієнти та статуси";
        ClientSize = new Size(420, 260);

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 44,
            Padding = new Padding(8)
        };
        topPanel.Controls.AddRange([_statusCombo, _countLabel]);

        Controls.AddRange([_clientsList, topPanel]);

        _statusCombo.Items.Add("Усі");
        foreach (var status in _clients.Select(c => c.Status).Distinct())
            _statusCombo.Items.Add(status);

        _statusCombo.SelectedIndexChanged += (_, _) => ApplyFilter();
        _statusCombo.SelectedIndex = 0;
    }

    private void ApplyFilter()
    {
        var selectedStatus = _statusCombo.SelectedItem?.ToString() ?? "Усі";

        var filtered = selectedStatus == "Усі"
            ? _clients
            : _clients.Where(c => c.Status == selectedStatus);

        Render(filtered);
    }

    private void Render(IEnumerable<(string Name, string Status)> items)
    {
        _clientsList.BeginUpdate();
        _clientsList.Items.Clear();

        foreach (var client in items)
            _clientsList.Items.Add($"{client.Name} — {client.Status}");

        _clientsList.EndUpdate();
        _countLabel.Text = $"Кількість: {_clientsList.Items.Count}";
    }
}
