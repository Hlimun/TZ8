using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using TZ8.Infrastructure;

namespace TZ8.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<City> Cities { get; }
        public ICommand OpenDetailCommand { get; }

        public MainViewModel()
        {
            Cities = new ObservableCollection<City>(GetCities());
            OpenDetailCommand = new RelayCommand(OpenDetail);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OpenDetail(object param)
        {
            var city = param as City;
            var detailView = new DetailView();
            detailView.DataContext = new DetailViewModel(Cities, city);
            detailView.Show();
        }

        private List<City> GetCities() => new List<City>
        {
            new City("Чебоксары (Шупашкар)",           "Столица республики и самый крупный город. Расположен на правом берегу Волги, речной порт. Самый старый город Чувашии — упомянут в источниках с 1469 года. Известен набережной, монументом «Мать-покровительница» и, кстати, памятником Родину-мать чуть не в каждом путеводителе — Анисимовым-бульварам прогуляться одно удовольствие.", "Images/Cheb.jpg"),
            new City("Новочебоксарск (Çĕнĕ Шупашкар)", "Город-спутник Чебоксар в 17 км от столицы, возник в 1960 году как посёлок строителей Чебоксарской ГЭС, статус города — с 1965 года. Второй по численности в республике, крупный центр химической промышленности.",                                                                                                                       "Images/Nvocheb.jpg"),
            new City("Алатырь (Улатӑр)",               "Основан в 1552 году как крепость по приказу Ивана Грозного — один из древнейших городов Среднего Поволжья. Транспортный узел на границе с Мордовией, славится сохранившейся исторической застройкой и монастырями.",                                                                                                                     "Images/Alatyr.jpg"),
            new City("Канаш (Канаш)",        "Вырос из посёлка при станции Шихраны (железнодорожная ветка открыта в 1893 году), город — с 1925 года. Это «железнодорожная столица» Чувашии: один из главных транспортных и индустриальных центров республики.",                                                                                                                        "Images/Kanash.jpg"),
            new City("Шумерля (Çĕмĕрле)",              "Город на реке Суре в 110 км от Чебоксар, статус города — с 1937 года. Развиты машиностроение и мебельная промышленность. Живописное место — Сура рядом с сосновыми лесами.",                                                                                                                                                             "Images/Shumerlya.jpg"),
            new City("Козловка (Куславкка)",           "Город с 1967 года на правом берегу Волги в Козловском районе. Здесь расположен Чувашский государственный художественный музей — филиал известен коллекциями живописи.",                                                                                                                                                                  "Images/Kozlovka.jpg"),
            new City("Мариинский Посад (Сĕнтĕрвăрри)", "До 1856 года — село Сундырь. Небольшой уютный городок на Волге с храмами и старинными купеческими домами — одно из самых атмосферных мест республики.",                                                                                                                                                                                  "Images/MariinskyPosad.jpg"),
            new City("Цивильск (Çĕрпӳ)",               "Город с 1781 года на реке Цивиль. Главная достопримечательность — Троицкий монастырь и собор, стоящие на возвышении над рекой, вид отсюда открывается замечательный.",                                                                                                                                                                   "Images/Tsivilsk.jpg"),
            new City("Ядрин (Етĕрне)",                 "Город с 1708 года на реке Суре, один из старейших в республике. Тихий провинциальный городок с сохранившимися церквями и живописными видами на реку.",                                                                                                                                                                                   "Images/Yadrin.jpg")
        };
    }

}
