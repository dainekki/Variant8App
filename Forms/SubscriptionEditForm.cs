using Variant8App.Models;

namespace Variant8App.Forms;

public class SubscriptionEditForm : Form
{
    public Subscription Item { get; }
    readonly TextBox nameBox = new() { MaxLength = 100 };
    readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short };
    readonly CheckBox status = new() { Text = "Подписка активна" };
    readonly NumericUpDown price = new() { DecimalPlaces = 2, Maximum = 99999999, Increment = 1 };

    public SubscriptionEditForm(Subscription? existing = null)
    {
        Item = existing ?? new Subscription();
        Text = existing == null ? "Добавление" : "Редактирование";
        Font = new Font("Segoe UI", 10);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(440, 390);
        nameBox.Text = Item.ServiceName;
        status.Checked = Item.IsActive;
        price.Value = Item.MonthlyPrice;
        date.Value = Item.NextBillingDate;
        Field("Название сервиса", nameBox, 16);
        Field("Стоимость в месяц, BYN", price, 84);
        Field("Следующее списание", date, 160);
        status.SetBounds(20, 270, 395, 32);
        var ok = new Button { Text = "Сохранить", BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
        ok.SetBounds(163, 327, 130, 40);
        cancel.SetBounds(301, 327, 119, 40);
        Controls.AddRange([status, ok, cancel]);
        AcceptButton = ok;
        CancelButton = cancel;
        ok.Click += (_, _) => SaveItem();
    }

    void Field(string text, Control control, int y, int height = 30)
    {
        var label = new Label { Text = text };
        label.SetBounds(20, y, 400, 23);
        control.SetBounds(20, y + 25, 400, height);
        Controls.AddRange([label, control]);
    }

    void SaveItem()
    {
        if (string.IsNullOrWhiteSpace(nameBox.Text))
        {
            MessageBox.Show(this, "Введите название.");
            nameBox.Focus();
            return;
        }
        if (price.Value <= 0)
        {
            MessageBox.Show(this, "Стоимость должна быть больше нуля.");
            price.Focus();
            return;
        }
        Item.MonthlyPrice = price.Value;
        Item.NextBillingDate = date.Value.Date;
        Item.ServiceName = nameBox.Text.Trim();
        Item.IsActive = status.Checked;
        DialogResult = DialogResult.OK;
    }
}
