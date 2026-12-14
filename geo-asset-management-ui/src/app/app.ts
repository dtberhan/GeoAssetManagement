import {
  Component,
  CUSTOM_ELEMENTS_SCHEMA,
  OnInit
} from '@angular/core';

import { AssetService } from './services/asset-service';
import { Asset } from './models/asset';

// Register ArcGIS web components
import '@arcgis/map-components/components/arcgis-map';
import '@arcgis/map-components/components/arcgis-zoom';

//GraphicsLayer to create a marker for every asset returned by API
import GraphicsLayer from '@arcgis/core/layers/GraphicsLayer';
import Graphic from '@arcgis/core/Graphic';
import Point from '@arcgis/core/geometry/Point';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class AppComponent implements OnInit {

  assets: Asset[] = [];
  private graphicsLayer = new GraphicsLayer();
  constructor(private assetService: AssetService) {}

  ngOnInit(): void {
    this.loadAssets();
  }

  loadAssets(): void {
    this.assetService.getAssets().subscribe({
      next: (data) => {
        this.assets = data;
        console.log('Assets loaded:', this.assets);
      },
      error: (error) => {
        console.error('Error loading assets:', error);
      }
    });

    this.displayAssets();
  }

  onMapReady(event: CustomEvent): void {

  const mapElement = event.target as HTMLArcgisMapElement;

  const view = mapElement.view;

  if(!view || !view.map){
    console.error("ArcGis map is not ready!")
    return;
  }

  view.map.add(this.graphicsLayer);

  this.displayAssets();
}

displayAssets(): void {

  this.graphicsLayer.removeAll();

  this.assets.forEach(asset => {

    const point = new Point({
      longitude: asset.longitude,
      latitude: asset.latitude
    });

    const marker = new Graphic({
      geometry: point,

      symbol: {
        type: 'simple-marker',
        color: 'red',
        size: '12px',
        outline: {
          color: 'white',
          width: 1
        }
      },

      attributes: {
        id: asset.id,
        name: asset.name,
        assetType: asset.assetType
      },

      popupTemplate: {
        title: '{name}',
        content: `
          <b>Asset Type:</b> {assetType}<br>
          <b>Asset ID:</b> {id}
        `
      }
    });

    this.graphicsLayer.add(marker);

  });
}
}