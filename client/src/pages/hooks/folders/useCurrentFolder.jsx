import { useState } from "react";
import API from "../../../Axios";

export const useCurrentFolder = () => {
    const [result,setResult] = useState()
    const [loading,setLoading] = useState(true);
    const getCurrentFolder = async (params) => {
        try {
            const res = await API.post("/folder/current_folder",params)
            console.log(res)
            setResult(res)
            setLoading(false)
        }
        catch(err) {
            setLoading(false)
            throw err;
        }
    }
    return {getCurrentFolder,result,loading}
}