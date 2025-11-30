import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { IPhoneRead } from '../../models/phone/IPhoneRead';
import { PhoneService } from '../../services/phone-service';

@Component({
  selector: 'app-phone',
  imports: [CommonModule],
  templateUrl: './phone.html',
  styleUrl: './phone.css',
})
export class Phone implements OnInit{
  phones: IPhoneRead[] = [];
  defaultImage = 'assets/images/phone-default.png';

  constructor(
    private phoneService: PhoneService
  ){}

  ngOnInit(): void {
    this.loadPhones();
  }

  loadPhones() : void{
    this.phoneService.getAllPhones().subscribe({
      next: (data: IPhoneRead[]) => {
        this.phones = data.map(phone => ({
          ...phone,
          image: this.defaultImage || 'assets/images/phone-default.png'
        }));
        console.log('Phones loaded', this.phones);
      },
      error: (err: any) => {
        console.error('Error fetching phones');
      },
    });
  }

}
