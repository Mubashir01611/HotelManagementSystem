// Static presentation for each room type. Prices and availability come from the API.
export interface RoomCategoryInfo {
  name: string;
  image: string;
  tagline: string;
  features: string[];
}

export const ROOM_CATEGORY_INFO: { [roomType: number]: RoomCategoryInfo } = {
  0: {
    name: 'Single Room',
    image: 'assets/room1.jpg',
    tagline: 'Cozy and quiet, ideal for solo travelers.',
    features: ['Twin bed', 'Work desk', 'Up to 1 guest'],
  },
  1: {
    name: 'Double Room',
    image: 'assets/room9.jpg',
    tagline: 'Spacious comfort for couples or friends.',
    features: ['Queen or twin beds', 'Balcony options', 'Up to 2 guests'],
  },
  2: {
    name: 'Suite',
    image: 'assets/room8.jpg',
    tagline: 'Our most spacious rooms, with a separate living area.',
    features: ['King bed', 'Living room', 'Premium amenities'],
  },
};

export function roomCategoryInfo(roomType: number | string): RoomCategoryInfo {
  return ROOM_CATEGORY_INFO[Number(roomType)] ?? { name: 'Room', image: 'assets/room1.jpg', tagline: '', features: [] };
}
