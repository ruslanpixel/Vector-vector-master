import { DatePipe } from '@angular/common';
import { AfterViewInit, ElementRef, HostListener, OnDestroy, Renderer2 } from '@angular/core';
import { isNonEmptyArray, isNullOrUndefined, minutesToHoursAndMinutes, minutesToRoundedHours } from '@app/functions';
import { Chart, ChartConfiguration, ChartLayoutPaddingObject } from 'chart.js';
import { Observable, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { ChartModel } from '../../models';

export abstract class AnalyticsBaseGraphComponent implements AfterViewInit, OnDestroy {
  protected abstract canvasReference: ElementRef;
  protected readonly chartHeight: number = 150;
  protected readonly subscription: Subscription = new Subscription();

  protected abstract chartData$: Observable<ChartModel[]>;
  protected readonly chartConfiguration: ChartConfiguration = {
    type: 'lineWithVerticalLine',
    data: {
      labels: [],
      datasets: []
    },
    options: {
      animation: {
        duration: 0
      },
      elements: {
        point: {
          radius: 0
        },
        line: {
          tension: 0
        }
      },
      responsive: false,
      maintainAspectRatio: false,
      layout: {
        padding: {
          left: 20,
          right: 20,
          top: 0,
          bottom: 0
        }
      },
      scales: {
        yAxes: [
          {
            type: 'linear',
            display: true,
            position: 'left',
            ticks: {
              maxTicksLimit: 7,
              beginAtZero: true,
              stepSize: 60,
              callback(value: number, index: number, values: number[]): number {
                const lastValueIndex: number = values.length - 1;

                if (index !== lastValueIndex && minutesToRoundedHours(value) === 0) {
                  return null;
                }
                return minutesToRoundedHours(value);
              }
            },

            gridLines: {
              drawOnChartArea: false
            },

            beforeFit(scale: any): void {
              const datasets: Chart.ChartDataSets[] = scale.chart.config.data.datasets;

              if (isNonEmptyArray(datasets)) {
                const hourInMinutes: number = 60;
                const [actualTimeData, plannedTimeData]: Chart.ChartDataSets[] = datasets;
                const maxActualTimeData: number = Math.max(...(actualTimeData.data as number[]));
                const maxplannedTimeData: number = Math.max(...(plannedTimeData.data as number[]));

                scale.max = Math.max(maxActualTimeData, maxplannedTimeData) + hourInMinutes;
              }
            }
          }
        ],
        xAxes: [
          {
            ticks: {
              autoSkip: true,
              maxTicksLimit: 20
            }
          }
        ]
      },
      legend: {
        display: true
      },
      tooltips: {
        xPadding: 12,
        yPadding: 12,
        enabled: true,
        mode: 'label',
        intersect: false,
        callbacks: {
          label(tooltipItem: Chart.ChartTooltipItem): string {
            return `${minutesToHoursAndMinutes(Number(tooltipItem.value))} чел.ч`;
          }
        }
      }
    }
  };
  public chart: Chart;

  constructor(protected readonly renderer: Renderer2, protected readonly datePipe: DatePipe) {}

  protected setCanvasSize(width: number, height: number): void {
    this.renderer.setStyle(this.canvasReference.nativeElement, 'width', `${width}px`);
    this.renderer.setStyle(this.canvasReference.nativeElement, 'height', `${height}px`);
    this.chart.resize();
  }

  protected getChartData(): Subscription {
    return this.chartData$
      .pipe(
        tap((chartData: ChartModel[]) => {
          const totalActualData: Chart.ChartDataSets = {
            label: 'Фактическое время, чел.ч',
            data: [],
            backgroundColor: 'rgba(174, 211, 232, 0.7)'
          };
          const totalPlannedData: Chart.ChartDataSets = {
            label: 'Запланированное время, чел.ч',
            data: [],
            backgroundColor: 'rgba(246, 130, 133, 0.7)'
          };
          const labels: string[] = [];
          chartData.forEach((chartEntity: ChartModel) => {
            const label: string = `${this.datePipe.transform(chartEntity.leftDate, 'shortDate')}`;

            labels.push(label);
            totalActualData.data.push(chartEntity.totalActualMinutes);
            totalPlannedData.data.push(chartEntity.totalPlannedMinutes);
          });
          this.chart.data.labels = labels;
          this.chart.data.datasets = [totalActualData, totalPlannedData];

          this.chart.update();
        })
      )
      .subscribe();
  }

  protected addVerticalLineDrawer(): void {
    Chart.defaults.lineWithVerticalLine = Chart.defaults.line;
    Chart.controllers.lineWithVerticalLine = Chart.controllers.line.extend({
      draw(ease: number): void {
        Chart.controllers.line.prototype.draw.call(this, ease);

        if (this.chart.tooltip._active && this.chart.tooltip._active.length) {
          const activePoint: any = this.chart.tooltip._active[0];
          const canvas: CanvasRenderingContext2D = this.chart.ctx;
          const tooltipPosition: number = activePoint.tooltipPosition().x;
          const topY: number = this.chart.legend.bottom;
          const bottomY: number = this.chart.chartArea.bottom;

          canvas.save();
          canvas.beginPath();
          canvas.moveTo(tooltipPosition, topY);
          canvas.lineTo(tooltipPosition, bottomY);
          canvas.lineWidth = 3;
          canvas.strokeStyle = 'rgba(100, 100, 230, 0.8)';
          canvas.stroke();
          canvas.restore();
        }
      }
    });
  }

  public ngAfterViewInit(): void {
    this.chart = new Chart(this.canvasReference.nativeElement, this.chartConfiguration);
    this.subscription.add(this.getChartData());
    this.addVerticalLineDrawer();
    requestAnimationFrame(() => this.adjustCanvasSize());
  }

  @HostListener('window:resize')
  public adjustCanvasSize(): void {
    if (!isNullOrUndefined(this.chart)) {
      const padding: ChartLayoutPaddingObject = this.chartConfiguration.options.layout
        .padding as ChartLayoutPaddingObject;
      const paddingOffset: number = padding.top + padding.bottom;

      const height: number = this.chartHeight + paddingOffset;

      this.setCanvasSize(window.innerWidth, height);
      this.chart.resize();
      this.chart.update();
    }
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
}
