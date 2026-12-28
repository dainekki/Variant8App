using Variant8App.Models;

namespace Variant8App.Controls;

public class SubscriptionCard : UserControl
{
    public event EventHandler<Subscription>? OnEditRequested;
    public event EventHandler<Subscription>? OnDeleteRequested;
    public event EventHandler<Subscription>? OnStatusChanged;
    public Subscription SubscriptionData { get; private set; } = null!;
    readonly Label title = new() { AutoEllipsis = true, UseMnemonic = false };
    readonly Label details = new() { AutoEllipsis = true, UseMnemonic = false };
    readonly Label date = new();
    readonly CheckBox status = new() { Text = "Активна" };
    readonly Button edit = new() { Text = "Изменить" };
    readonly Button remove = new() { Text = "Удалить", ForeColor = Color.Firebrick };

    public SubscriptionCard()
    {
        Size = new Size(640, 115);
        Margin = new Padding(0, 0, 0, 10);
        Controls.AddRange([title, details, date, status, edit, remove]);
        title.SetBounds(14, 9, 388, 26);
        details.SetBounds(14, 38, 388, 44);
        date.SetBounds(14, 84, 388, 26);
        status.SetBounds(422, 14, 200, 30);
        edit.SetBounds(420, 58, 102, 36);
        remove.SetBounds(528, 58, 100, 36);
        foreach (var item in new[] { title, details, date })
            item.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        foreach (var item in new Control[] { edit, remove, status })
            item.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        edit.Click += (_, _) => OnEditRequested?.Invoke(this, SubscriptionData);
        remove.Click += (_, _) => OnDeleteRequested?.Invoke(this, SubscriptionData);
        status.Click += (_, _) =>
        {
            SubscriptionData.IsActive = status.Checked;
            RefreshStyle();
            OnStatusChanged?.Invoke(this, SubscriptionData);
        };
    }

    public void BindData(Subscription item)
    {
        SubscriptionData = item;
        title.Text = item.ServiceName;
        status.Checked = item.IsActive;
        details.Text = $"{item.MonthlyPrice:N2} BYN в месяц";
        date.Text = $"Следующее списание · {item.NextBillingDate:dd.MM.yyyy}";
        RefreshStyle();
    }

    void RefreshStyle()
    {
        bool muted = !SubscriptionData.IsActive;
        title.Font = new Font(Font, FontStyle.Bold);
        title.ForeColor = muted ? Color.Gray : Color.FromArgb(25, 45, 70);
        BackColor = muted ? Color.WhiteSmoke : Color.White;
        date.ForeColor = !muted && SubscriptionData.NextBillingDate < DateTime.Today ? Color.Firebrick : Color.Teal;
    }
}
