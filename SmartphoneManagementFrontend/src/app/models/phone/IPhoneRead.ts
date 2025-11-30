import { IManufacturerRead } from "./IManufacturerRead";
import { ISpecRead } from "./ISpecRead";

export interface IPhoneRead{
    id: number;
    name: string;
    price: number;

    manufacturerId: number;
    specId: number;

    manufacturer: IManufacturerRead;
    smartPhoneSpec: ISpecRead;

    image?: string;
}