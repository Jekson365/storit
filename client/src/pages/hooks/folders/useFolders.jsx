import { useState } from "react"
import API from "../../../Axios"

export const useFolders = () => {
    const [result,setResult] = useState(null)
    const getFolders = async (params) => {
        try {
            const res = await API.post("/folder/byuser/" + params)
            setResult(res.data)
            return res;
        }catch(err) {
            throw err
        }
    }

    return {getFolders,result}
}