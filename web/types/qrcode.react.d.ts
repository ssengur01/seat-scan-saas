declare module 'qrcode.react' {
  import { Component } from 'react';

  export interface QRCodeCanvasProps {
    value: string;
    size?: number;
    level?: 'L' | 'M' | 'Q' | 'H';
    includeMargin?: boolean;
    id?: string;
  }

  export class QRCodeCanvas extends Component<QRCodeCanvasProps> {}
}
