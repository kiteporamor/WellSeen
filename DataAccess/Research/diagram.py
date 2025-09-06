import matplotlib.pyplot as plt

# Данные
booking_counts = [10, 50, 100, 200, 500, 1000]
non_indexed_results = [0.0015, 0.0044, 0.0058, 0.0086, 0.0130, 0.0165]
indexed_results = [0.0009, 0.0011, 0.0014, 0.0018, 0.0025, 0.0036]

# Настройка стиля
plt.figure(figsize=(12, 7))

# Построение графиков
plt.plot(booking_counts, non_indexed_results,
         marker='o',
         linestyle='-',
         linewidth=2,
         markersize=8,
         color='#d62728',
         label='Без индексов')

plt.plot(booking_counts, indexed_results,
         marker='s',
         linestyle='--',
         linewidth=2,
         markersize=8,
         color='#2ca02c',
         label='С индексами')

# Настройка осей и заголовка
plt.title('Сравнение времени выполнения запроса с индексами и без', fontsize=14, pad=20)
plt.xlabel('Количество запросов', fontsize=12)
plt.ylabel('Среднее время выполнения (сек)', fontsize=12)
plt.legend(fontsize=12, loc='upper left')

# Логарифмическая шкала для оси X (для лучшего отображения)
plt.xscale('log')
plt.xticks(booking_counts, labels=booking_counts)

# Сетка
plt.grid(True, which='both', linestyle='--', alpha=0.6)

# Улучшаем отображение
plt.tight_layout()

# Сохраняем график
plt.savefig('performance_comparison_line.png', dpi=300, bbox_inches='tight')
plt.show()