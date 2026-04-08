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

export interface Faq {
  id?: string;
  question: string;
  answer: string;
  order: number;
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
