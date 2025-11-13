using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MS_Add_Parameter.View
{
    /// <summary>
    /// Логика взаимодействия для AppParameterWindow.xaml
    /// </summary>
    public partial class AddParameterWindow : Window
    {
        /// <summary>
        /// Количество объектов
        /// </summary>
        private readonly int objectsCount;

        /// <summary>
        /// Имя параметра
        /// </summary>
        private readonly string parameterName;

        public AddParameterWindow(int _objectsCount, string _parameterName)
        {
            InitializeComponent();
            this.objectsCount = _objectsCount;
            this.parameterName = _parameterName;
            Setup();
        }

        private void Setup()
        {
            var objWord = GetObjectWord(objectsCount);
            this.InfoText.Text = $"Параметр {parameterName} будет добавлен {objectsCount} {objWord}";
        }

        /// <summary>
        /// Получение слова в нужном виде по числу
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        private string GetObjectWord(int count)
        {
            // заканчиваются на 1, но не заканчиваются на 11 - объекту, остальное - объектам
            return count % 10 == 1 && count % 100 != 11 ? "объекту" : "объектам";
        }

        // если нажали выполнить, то возвращаем true
        private void Execute(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        // если окно закрыли через крестик, то вернет null
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
        }
    }
}
