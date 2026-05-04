import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-footer',
  imports: [],
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.css'
})
export class FooterComponent implements OnInit{

  date: string = '';

  ngOnInit(): void {
    const currentYear = new Date().getFullYear(); 
    this.date = currentYear.toString(); 
  }

}
