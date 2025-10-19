import { Injectable, EventEmitter } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({
  providedIn: 'root'
})
export class Signalr {
  private hubConnection!: signalR.HubConnection;

  public userUpdated = new EventEmitter<any>();

  constructor() { }

  public startConnection = () => {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5286/userupdateshub',{

      accessTokenFactory: () => sessionStorage.getItem("authToken")|| "",
       transport: signalR.HttpTransportType.ServerSentEvents | signalR.HttpTransportType.LongPolling | signalR.HttpTransportType.WebSockets
  }).configureLogging(signalR.LogLevel.Information) 
      .withAutomaticReconnect()
      .build();

    this.addUserUpdateListener();

    this.hubConnection
      .start()
      .then(() => console.log('SignalR Connected'))
      .catch(err => console.error('Connection failed: ', err));

    // Handle reconnecting/reconnected (optional but helpful)
    // this.hubConnection.onreconnecting(() => console.log('Reconnecting...'));
    // this.hubConnection.onreconnected(connectionId => console.log('Reconnected! ID:', connectionId));

    this.hubConnection.onclose(async () => {
      console.warn('Connection closed. Attempting to reconnect...');
      // await this.startConnection(); // Auto-reconnect
    });
  }

  public addUserUpdateListener = () => {
    this.hubConnection.on('ReceiveUserUpdate', (data) => {
      console.log('Received user update:', data);
      this.userUpdated.emit(data); // Notify components
    });
  }

  public stopConnection = () => {
    this.hubConnection.stop().then(() => console.log('Connection stopped manually'));
  }
}