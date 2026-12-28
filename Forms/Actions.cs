using Variant8App.Models;

namespace Variant8App.Forms;

public partial class MainForm
{
    partial void Edit(Subscription? item)
    {
        using var form = new SubscriptionEditForm(item);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        Save(db =>
        {
            if (item == null) db.Subscriptions.Add(form.Item);
            else db.Subscriptions.Update(form.Item);
        });
    }

    partial void Delete(Subscription item)
    {
        var answer = MessageBox.Show(this, $"Удалить «{item.ServiceName}»?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer == DialogResult.Yes) Save(db => db.Subscriptions.Remove(item));
    }
}
