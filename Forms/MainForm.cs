using Microsoft.EntityFrameworkCore;
using Variant8App.Controls;
using Variant8App.Data;
using Variant8App.Models;

namespace Variant8App.Forms;

public partial class MainForm : Form
{
    readonly FlowLayoutPanel list = new()
    {
        Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
        WrapContents = false, AutoScroll = true
    };
    readonly Label summary = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    readonly Button add = new() { Text = "+ Добавить", Dock = DockStyle.Right, Width = 145,
        BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

    public MainForm()
    {
        Text = "Менеджер подписок";
        Font = new Font("Segoe UI", 10);
        MinimumSize = new Size(680, 380);
        ClientSize = new Size(790, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Padding = new Padding(18);
        BackColor = Color.FromArgb(237, 241, 245);
        var header = new Panel { Dock = DockStyle.Top, Height = 62, Padding = new Padding(0, 4, 0, 14) };
        header.Controls.Add(summary);
        header.Controls.Add(add);
        Controls.Add(list);
        Controls.Add(header);
        list.ClientSizeChanged += (_, _) => ResizeCards();
        add.Click += (_, _) => Edit(null);
        Shown += (_, _) => LoadItems();
    }

    void ResizeCards()
    {
        foreach (Control card in list.Controls)
            card.Width = Math.Max(1, list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
    }

    void LoadItems()
    {
        list.SuspendLayout();
        try
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
            var items = db.Subscriptions.AsNoTracking()
                .OrderByDescending(x => x.IsActive).ThenBy(x => x.NextBillingDate).ToList();
            var active = items.Where(x => x.IsActive).ToList();
            summary.Text = $"Активных подписок — {active.Count} из {items.Count}    •    {active.Sum(x => x.MonthlyPrice):N2} BYN в месяц";
            while (list.Controls.Count > 0) list.Controls[0].Dispose();
            if (items.Count == 0)
                list.Controls.Add(new Label { Text = "Список пуст. Нажмите «Добавить».", Height = 42 });
            foreach (var item in items)
            {
                var card = new SubscriptionCard();
                card.BindData(item);
                card.OnStatusChanged += (_, row) => Save(db => db.Subscriptions.Update(row));
                card.OnEditRequested += (_, row) => Edit(row);
                card.OnDeleteRequested += (_, row) => Delete(row);
                list.Controls.Add(card);
            }
            ResizeCards();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.GetBaseException().Message, "Ошибка загрузки");
        }
        finally { list.ResumeLayout(); }
    }

    void Save(Action<AppDbContext> change)
    {
        try
        {
            using var db = new AppDbContext();
            change(db);
            db.SaveChanges();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.GetBaseException().Message, "Не удалось сохранить");
        }
        LoadItems();
    }

    partial void Edit(Subscription? item);
    partial void Delete(Subscription item);
}
