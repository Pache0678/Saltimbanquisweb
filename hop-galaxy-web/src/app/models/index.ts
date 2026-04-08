export interface User {
  id?: string;
  email: string;
  nombre: string;
  apellidos?: string;
  telefono?: string;
  fechaNacimiento?: string;
  centroFavorito?: string;
}

export interface Booking {
  id: string;
  userEmail: string;
  details: any;
  status: 'active' | 'archived';
  createdAt: string;
}

export interface Tarifa {
  id?: string;
  name: string;
  category: string;
  who?: string;
  price: number;
  unit?: string;
  note?: string;
  isFeatured: boolean;
  featuredTag?: string;
  image?: string;
  isPack?: boolean;
  minQuantity?: number;
  basePeopleCount?: number;
  extraPrice?: number;
}

export interface Center {
  id?: string;
  slug: string;
  name: string;
  address: string;
  phone: string;
  email: string;
  instagram?: string;
  tiktok?: string;
  schedules: { day: string; hours: string }[];
}

export interface Faq {
  id?: string;
  question: string;
  answer: string;
  order: number;
}
