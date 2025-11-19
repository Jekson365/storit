import { useState } from "react";
import API from "../../../Axios";

export const useAssignPacket = () => {
    const [result,setResult]= useState({})
    const assignPacket = async (userId,packetId) => {
        try {
            await API.post(`/assign?userId=${userId}&packetId=${packetId}`,{userId: userId,packetId: packetId})
                .then((res)=> {
                    setResult(res.data)
                })
        }catch(err) {
            throw err;
        }
    }

    return {assignPacket,result}
}